using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IDivisionService
    {
        Task<ServiceResponse<List<Division>>> GetDivisions();
        Task<ServiceResponse<Division>> GetDivision(int divisionID);
        Task<ServiceResponse> AddDivision(Division division);
        Task<ServiceResponse> UpdateDivision(Division division);
        Task<ServiceResponse> DeleteDivision(int divisionID);
    }
}