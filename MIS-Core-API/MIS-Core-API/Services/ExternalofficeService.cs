using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class ExternalofficeService : IExternalofficeService
    {
        private readonly MISCoreDBContext _dbContext;

        public ExternalofficeService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<List<Externaloffice>>> GetAllExternalOffices()
        {
            List<Externaloffice> offices = await _dbContext.ExternalOffice.ToListAsync();
            ServiceResponse<List<Externaloffice>> response = new()
            {
                Success = true,
                Status = 200,
                Data = offices
            };
            return response;
        }

        public async Task<ServiceResponse<Externaloffice>> GetExternalOfficeById(int officeID)
        {
            ServiceResponse<Externaloffice> response = new();
            Externaloffice? office = await _dbContext.ExternalOffice.FindAsync(officeID);
            if (office == null)
            {
                response.Success = false;
                response.Message = "External office not found.";
                response.Status = 404;
                return response;
            }
            response.Success = true;
            response.Status = 200;
            response.Data = office;
            return response;
        }

        public async Task<ServiceResponse> AddExternalOffice(Externaloffice externalOffice)
        {
            if (string.IsNullOrEmpty(externalOffice.OfficeName))
                throw new ValidationException(new ErrorResponse("Office name is required"));

            ServiceResponse response = new();
            if (!IsExternalOfficeExist(externalOffice))
            {
                externalOffice.IsActive = true;
                _dbContext.Add(externalOffice);
                await _dbContext.SaveChangesAsync();
                response.Success = true;
                response.Message = "Added successfully";
            }
            else
                throw new ValidationException(new ErrorResponse("External office with the same name or email already exists"));

            return response;
        }

        public async Task<ServiceResponse> UpdateExternalOffice(Externaloffice externalOffice)
        {
            if (string.IsNullOrEmpty(externalOffice.OfficeName))
                throw new ValidationException(new ErrorResponse("Office name is required"));

            ServiceResponse response = new();
            Externaloffice? toUpdate = await _dbContext.ExternalOffice
                .SingleOrDefaultAsync(o => o.ExternalofficeID == externalOffice.ExternalofficeID);

            if (toUpdate != null)
            {
                if (!IsExternalOfficeExist(externalOffice))
                {
                    toUpdate.OfficeName = externalOffice.OfficeName;
                    toUpdate.ContactPerson = externalOffice.ContactPerson;
                    toUpdate.ContactNo = externalOffice.ContactNo;
                    toUpdate.EmailAddress = externalOffice.EmailAddress;
                    toUpdate.IsActive = externalOffice.IsActive;

                    _dbContext.Entry(toUpdate).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();

                    response.Success = true;
                    response.Message = "Updated successfully";
                }
                else
                {
                    throw new ValidationException(new ErrorResponse("External office with the same name or email already exists"));
                }
            }
            else
            {
                throw new NotFoundException(new ErrorResponse("External office not found"));
            }
            return response;
        }

        public async Task<ServiceResponse> DeleteExternalOffice(int officeID)
        {
            ServiceResponse response = new();
            try
            {
                Externaloffice? office = await _dbContext.ExternalOffice.SingleOrDefaultAsync(o => o.ExternalofficeID == officeID);
                if (office != null)
                {
                    office.IsActive = false;
                    _dbContext.Entry(office).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    response.Success = true;
                    response.Message = "Deleted successfully";
                }
                else
                {
                    throw new NotFoundException(new ErrorResponse("External office not found"));
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency error when deleting external office {officeID}: {ex.Message}");
                response.Success = true;
                response.Message = "Deleted successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred: {ex.Message}";
            }
            return response;
        }

        // Helper methods

        private bool IsExternalOfficeExist(Externaloffice office)
        {
            Externaloffice? toCheck = _dbContext.ExternalOffice.AsNoTracking()
                .Where(o => (o.OfficeName.Equals(office.OfficeName) || o.EmailAddress.Equals(office.EmailAddress))
                            && o.ExternalofficeID != office.ExternalofficeID)
                .FirstOrDefault();
            return (toCheck != null);
        }
    }
}
