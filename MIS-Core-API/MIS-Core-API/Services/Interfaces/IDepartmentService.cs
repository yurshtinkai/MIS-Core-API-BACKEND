using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<ServiceResponse<List<Department>>> GetDepartments();
        Task<ServiceResponse<Department>> GetDepartment(int departmentID); 
        Task<ServiceResponse> AddDepartment(Department department);
        Task<ServiceResponse> UpdateDepartment(Department department);
        Task<ServiceResponse> DeleteDepartment(int departmentID);
    }
}