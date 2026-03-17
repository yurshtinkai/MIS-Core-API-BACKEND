using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface INationalofficeService
    {
        Task<ServiceResponse<List<NationalOffice>>> GetNationaloffices();
        Task<ServiceResponse<NationalOffice>> GetNationaloffice(int officeID);
        Task<ServiceResponse> AddNationaloffice(NationalOffice nationalOffice);
        Task<ServiceResponse> UpdateNationaloffice(NationalOffice nationalOffice);
        Task<ServiceResponse> DeleteNationaloffice(int officeID);
    }
}