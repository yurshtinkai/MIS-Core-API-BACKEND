using Microsoft.AspNetCore.Http;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<LoginUserVM>> AuthenticateUser(LoginDTO loginData);
        Task<ServiceResponse<object>> GetUserProfile(int personUserID);
        Task<ServiceResponse<bool>> UpdateUserProfile(int personUserID, UpdateProfileDTO updateData);
        Task<ServiceResponse<bool>> ChangeUserPassword(int userID, ChangePasswordDTO passwordData);
        Task<ServiceResponse<string>> UploadProfilePhoto(int personUserID, IFormFile file);
    }
}