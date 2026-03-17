using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services
{
    public class PersonUserService : IPersonUserService
    {
        private readonly MISCoreDBContext _context;

        public PersonUserService(MISCoreDBContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<PersonUserVM>>> GetAllPersonUsers()
        {
            try
            {
                var personUsers = await _context.PersonUser
                    .Include(pu => pu.Person)
                    .Include(pu => pu.User)
                        .ThenInclude(u => u.UserRoles)
                            .ThenInclude(ur => ur.Role)
                    .Where(pu => pu.Person != null && pu.User != null)
                    .Select(pu => new PersonUserVM
                    {
                        PersonUserID = pu.PersonUserID,
                        PersonID = pu.PersonID,
                        UserID = pu.UserID,
                        FirstName = pu.Person!.FirstName ?? "",
                        LastName = pu.Person!.LastName ?? "",
                        EmailAddress = pu.Person!.EmailAddress ?? "",
                        CellphoneNo = pu.Person!.CellphoneNo ?? "",
                        RoleName = pu.User!.UserRoles.FirstOrDefault() != null 
                            ? pu.User.UserRoles.FirstOrDefault()!.Role!.RoleName ?? "Employee"
                            : "Employee",
                        DepartmentName = pu.Person!.PersonDepartments.FirstOrDefault() != null
                            ? pu.Person.PersonDepartments.FirstOrDefault()!.Department!.DepartmentName ?? "N/A"
                            : "N/A",
                        IsActive = pu.User!.IsActive,
                        TasksAssigned = 0
                    })
                    .ToListAsync();

                return new ServiceResponse<List<PersonUserVM>>
                {
                    Data = personUsers,
                    Success = true,
                    Message = "Person users retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<PersonUserVM>>
                {
                    Success = false,
                    Message = $"Error retrieving person users: {ex.Message}"
                };
            }
        }

        public async Task<ServiceResponse<PersonUserVM>> GetPersonUser(int personUserID)
        {
            try
            {
                var personUser = await _context.PersonUser
                    .Include(pu => pu.Person)
                    .Include(pu => pu.User)
                        .ThenInclude(u => u.UserRoles)
                            .ThenInclude(ur => ur.Role)
                    .Where(pu => pu.PersonUserID == personUserID)
                    .Select(pu => new PersonUserVM
                    {
                        PersonUserID = pu.PersonUserID,
                        PersonID = pu.PersonID,
                        UserID = pu.UserID,
                        FirstName = pu.Person!.FirstName ?? "",
                        LastName = pu.Person!.LastName ?? "",
                        EmailAddress = pu.Person!.EmailAddress ?? "",
                        CellphoneNo = pu.Person!.CellphoneNo ?? "",
                        RoleName = pu.User!.UserRoles.FirstOrDefault() != null
                            ? pu.User.UserRoles.FirstOrDefault()!.Role!.RoleName ?? "Employee"
                            : "Employee",
                        DepartmentName = pu.Person!.PersonDepartments.FirstOrDefault() != null
                            ? pu.Person.PersonDepartments.FirstOrDefault()!.Department!.DepartmentName ?? "N/A"
                            : "N/A",
                        IsActive = pu.User!.IsActive,
                        TasksAssigned = 0
                    })
                    .FirstOrDefaultAsync();

                if (personUser == null)
                {
                    return new ServiceResponse<PersonUserVM>
                    {
                        Success = false,
                        Message = "Person user not found"
                    };
                }

                return new ServiceResponse<PersonUserVM>
                {
                    Data = personUser,
                    Success = true,
                    Message = "Person user retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PersonUserVM>
                {
                    Success = false,
                    Message = $"Error retrieving person user: {ex.Message}"
                };
            }
        }

        public async Task<ServiceResponse> CreatePersonUser(CreatePersonUserDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Check if username already exists
                var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Username == dto.Username);
                if (existingUser != null)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = "Username already exists"
                    };
                }

                // Check if email already exists
                var existingPerson = await _context.Person.FirstOrDefaultAsync(p => p.EmailAddress == dto.EmailAddress);
                if (existingPerson != null)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = "Email address already exists"
                    };
                }

                // Create Person
                var person = new Person
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    MiddleName = dto.MiddleName,
                    EmailAddress = dto.EmailAddress,
                    CellphoneNo = dto.CellphoneNo
                };
                _context.Person.Add(person);
                await _context.SaveChangesAsync();

                // Create User with hashed password
                var user = new User
                {
                    Username = dto.Username,
                    Password = PasswordHelper.HashPassword(dto.Password),
                    IsActive = true
                };
                _context.User.Add(user);
                await _context.SaveChangesAsync();

                // Create PersonUser link
                var personUser = new PersonUser
                {
                    PersonID = person.PersonID,
                    UserID = user.UserID
                };
                _context.PersonUser.Add(personUser);
                await _context.SaveChangesAsync();

                // Assign default role (Employee role - RoleID 6)
                var userRole = new UserRole
                {
                    UserID = user.UserID,
                    RoleID = dto.RoleID > 0 ? dto.RoleID : 6 // Default to Employee role (RoleID 6)
                };
                _context.UserRole.Add(userRole);
                await _context.SaveChangesAsync();

                // Assign department if provided
                if (dto.DepartmentID.HasValue && dto.DepartmentID.Value > 0)
                {
                    var personDepartment = new PersonDepartment
                    {
                        PersonID = person.PersonID,
                        DepartmentID = dto.DepartmentID.Value
                    };
                    _context.PersonDepartment.Add(personDepartment);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return new ServiceResponse
                {
                    Success = true,
                    Message = "User created successfully"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ServiceResponse
                {
                    Success = false,
                    Message = $"Error creating user: {ex.Message}"
                };
            }
        }

        public async Task<ServiceResponse> UpdatePersonUser(int personUserID, UpdatePersonUserDTO dto)
        {
            try
            {
                var personUser = await _context.PersonUser
                    .Include(pu => pu.Person)
                    .Include(pu => pu.User)
                    .FirstOrDefaultAsync(pu => pu.PersonUserID == personUserID);

                if (personUser == null)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                // Update Person
                if (personUser.Person != null)
                {
                    personUser.Person.FirstName = dto.FirstName;
                    personUser.Person.LastName = dto.LastName;
                    personUser.Person.EmailAddress = dto.EmailAddress;
                    personUser.Person.CellphoneNo = dto.CellphoneNo;
                }

                // Update User status
                if (personUser.User != null)
                {
                    personUser.User.IsActive = dto.IsActive;
                }

                await _context.SaveChangesAsync();

                return new ServiceResponse
                {
                    Success = true,
                    Message = "User updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse
                {
                    Success = false,
                    Message = $"Error updating user: {ex.Message}"
                };
            }
        }

        public async Task<ServiceResponse> DeletePersonUser(int personUserID)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var personUser = await _context.PersonUser
                    .Include(pu => pu.User)
                    .FirstOrDefaultAsync(pu => pu.PersonUserID == personUserID);

                if (personUser == null)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                // Soft delete - just deactivate the user
                if (personUser.User != null)
                {
                    personUser.User.IsActive = false;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return new ServiceResponse
                {
                    Success = true,
                    Message = "User deleted successfully"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ServiceResponse
                {
                    Success = false,
                    Message = $"Error deleting user: {ex.Message}"
                };
            }
        }
    }
}
