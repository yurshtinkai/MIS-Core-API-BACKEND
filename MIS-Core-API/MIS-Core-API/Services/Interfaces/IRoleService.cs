using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IRoleService
    {
        Task<ServiceResponse<List<Role>>> GetRoles();
        Task<ServiceResponse> AddRole(Role role);
        Task<ServiceResponse> UpdateRole(Role role);
        Task<ServiceResponse> UpdateRole(int roleID, bool isActive);
        Task<ServiceResponse> DeleteRole(int roleID);
    }
}