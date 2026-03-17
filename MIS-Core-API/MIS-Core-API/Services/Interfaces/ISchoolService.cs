using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface ISchoolService
    {
        Task<ServiceResponse<List<School>>> GetSchools();
        Task<ServiceResponse<School>> GetSchool(int schoolID);
        Task<ServiceResponse> AddSchool(School school);
        Task<ServiceResponse> UpdateSchool(School school);
        Task<ServiceResponse> DeleteSchool(int schoolID);
    }
}
