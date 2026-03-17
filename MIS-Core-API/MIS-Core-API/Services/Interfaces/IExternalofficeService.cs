using System.Collections.Generic;
using System.Threading.Tasks;
using MIS_Core_API.Models;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IExternalofficeService
    {
        Task<ServiceResponse<List<Externaloffice>>> GetAllExternalOffices();
        Task<ServiceResponse<Externaloffice>> GetExternalOfficeById(int officeID);
        Task<ServiceResponse> AddExternalOffice(Externaloffice externalOffice);
        Task<ServiceResponse> UpdateExternalOffice(Externaloffice externalOffice);
        Task<ServiceResponse> DeleteExternalOffice(int officeID);
    }
}