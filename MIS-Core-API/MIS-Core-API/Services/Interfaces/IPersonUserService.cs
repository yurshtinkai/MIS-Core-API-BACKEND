using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IPersonUserService
    {
        Task<ServiceResponse<List<PersonUserVM>>> GetAllPersonUsers();
        Task<ServiceResponse<PersonUserVM>> GetPersonUser(int personUserID);
        Task<ServiceResponse> CreatePersonUser(CreatePersonUserDTO dto);
        Task<ServiceResponse> UpdatePersonUser(int personUserID, UpdatePersonUserDTO dto);
        Task<ServiceResponse> DeletePersonUser(int personUserID);
    }
}
