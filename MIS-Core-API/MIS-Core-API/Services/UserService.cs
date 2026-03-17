using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class UserService : IUserService
    {
        private readonly AppSettings _appConfig;
        private readonly MISCoreDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly int ExpireDays = 5;

        public UserService(IOptions<AppSettings> appConfig, MISCoreDBContext context, IMapper mapper)
        {
            _appConfig = appConfig.Value;
            _dbContext = context;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<LoginUserVM>> AuthenticateUser(LoginDTO loginData)
        {
            LoginUserVM? userVM = null;
            PersonUser? personUser = null;
            UserRole? userRole = null;
            await Task.Run(() =>
            {
                User? user = _dbContext.User.AsNoTracking().Where(u => u.Username.Equals(loginData.Username)).SingleOrDefault();
                if (user != null)
                {
                    //username case sensitive comparison
                    if (user.Username.CompareTo(loginData.Username) == 0)
                    {
                        if (PasswordHelper.VerifyPasswordHash(user.Password, loginData.Password))
                        {
                            //check if user account is active
                            if (user.IsActive)
                            {
                                //get person user record
                                personUser = _dbContext.PersonUser.AsNoTracking().Where(pu => pu.UserID == user.UserID).Include(pu => pu.Person).SingleOrDefault();
                                if (personUser != null)
                                {
                                    //get user role record
                                    userRole = _dbContext.UserRole.AsNoTracking().Where(ur => ur.UserID == user.UserID).Include(ur => ur.Role).SingleOrDefault();
                                    if (userRole != null)
                                    {
                                        //update user last login date
                                        user.LastLogin = DateTime.Now;
                                        _dbContext.Entry(user).State = EntityState.Modified;
                                        _dbContext.SaveChanges();
                                        //mask password before returning specific user data
                                        user.Password = "******";
                                        personUser.User = user;
                                        userVM = new LoginUserVM
                                        {
                                            PersonUser = personUser,
                                            UserRole = userRole,
                                            Token = AccessTokenHelper.GenerateToken(user, userRole, _appConfig.Secret, ExpireDays, personUser.PersonUserID),
                                            ExpireDays = this.ExpireDays
                                        };
                                    }
                                    else
                                        throw new UnauthorizedException(new ErrorResponse("Invalid account details"));
                                }
                                else
                                    throw new UnauthorizedException(new ErrorResponse("Invalid account details"));
                            }
                            else
                                throw new UnauthorizedException(new ErrorResponse("User account is inactive"));
                        }
                        else
                            throw new UnauthorizedException(new ErrorResponse("Invalid username or password"));
                    }
                    else
                        throw new UnauthorizedException(new ErrorResponse("Invalid username or password"));
                }
                else
                    throw new NotFoundException(new ErrorResponse("Invalid username or password"));
            });
            if (userVM == null)
                throw new UnauthorizedException(new ErrorResponse("Invalid account details"));

            ServiceResponse<LoginUserVM> response = new()
            {
                Success = true,
                Status = 200,
                Data = userVM
            };

            return response;
        }

        public async Task<ServiceResponse<object>> GetUserProfile(int personUserID)
        {
            var personUser = await _dbContext.PersonUser
                .Include(pu => pu.Person)
                .Include(pu => pu.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(pu => pu.PersonUserID == personUserID);

            if (personUser == null)
                throw new NotFoundException(new ErrorResponse("Profile not found"));

            var person = personUser.Person;
            var role = personUser.User?.UserRoles.FirstOrDefault()?.Role;

            var profileData = new
            {
                firstName = person?.FirstName,
                lastName = person?.LastName,
                middleName = person?.MiddleName,
                emailAddress = person?.EmailAddress,
                cellphoneNo = person?.CellphoneNo,
                photoFile = person?.PhotoFile,
                departmentName = "N/A",
                roleName = role?.RoleName ?? "No Role"
            };

            return new ServiceResponse<object>
            {
                Success = true,
                Status = 200,
                Data = profileData
            };
        }

        public async Task<ServiceResponse<bool>> UpdateUserProfile(int personUserID, UpdateProfileDTO updateData)
        {
            var personUser = await _dbContext.PersonUser
                .Include(pu => pu.Person)
                .FirstOrDefaultAsync(pu => pu.PersonUserID == personUserID);

            if (personUser == null || personUser.Person == null)
                throw new NotFoundException(new ErrorResponse("Profile not found"));

            if (!string.IsNullOrEmpty(updateData.FirstName))
                personUser.Person.FirstName = updateData.FirstName;
            if (!string.IsNullOrEmpty(updateData.LastName))
                personUser.Person.LastName = updateData.LastName;
            if (updateData.MiddleName != null)
                personUser.Person.MiddleName = updateData.MiddleName;
            if (!string.IsNullOrEmpty(updateData.EmailAddress))
                personUser.Person.EmailAddress = updateData.EmailAddress;
            if (updateData.CellphoneNo != null)
                personUser.Person.CellphoneNo = updateData.CellphoneNo;

            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = "Profile updated successfully"
            };
        }

        public async Task<ServiceResponse<bool>> ChangeUserPassword(int userID, ChangePasswordDTO passwordData)
        {
            var user = await _dbContext.User.FindAsync(userID);
            if (user == null)
                throw new NotFoundException(new ErrorResponse("User not found"));

            if (!PasswordHelper.VerifyPasswordHash(user.Password, passwordData.CurrentPassword))
                throw new UnauthorizedException(new ErrorResponse("Current password is incorrect"));

            user.Password = PasswordHelper.HashPassword(passwordData.NewPassword);
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = "Password changed successfully"
            };
        }

        public async Task<ServiceResponse<string>> UploadProfilePhoto(int personUserID, IFormFile file)
        {
            var personUser = await _dbContext.PersonUser
                .Include(pu => pu.Person)
                .FirstOrDefaultAsync(pu => pu.PersonUserID == personUserID);

            if (personUser == null || personUser.Person == null)
                throw new NotFoundException(new ErrorResponse("Profile not found"));

            if (file == null || file.Length == 0)
                throw new BadRequestException(new ErrorResponse("No file provided"));

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new BadRequestException(new ErrorResponse("File size exceeds 5MB limit"));

            // Validate file type (images only)
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                throw new BadRequestException(new ErrorResponse("Only image files (JPEG, PNG, GIF) are allowed"));

            // Convert to base64
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();
            var base64String = Convert.ToBase64String(fileBytes);
            var dataUrl = $"data:{file.ContentType};base64,{base64String}";

            // Store in PhotoFile column
            personUser.Person.PhotoFile = dataUrl;

            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<string>
            {
                Success = true,
                Status = 200,
                Data = dataUrl,
                Message = "Profile photo uploaded successfully"
            };
        }
    }
}