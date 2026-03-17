using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class NationalofficeService : INationalofficeService
    {
        private readonly MISCoreDBContext _dbContext;

        public NationalofficeService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<List<NationalOffice>>> GetNationaloffices()
        {
            List<NationalOffice> offices = await _dbContext.NationalOffice.ToListAsync();
            ServiceResponse<List<NationalOffice>> response = new()
            {
                Success = true,
                Status = 200,
                Data = offices
            };
            return response;
        }

        public async Task<ServiceResponse<NationalOffice>> GetNationaloffice(int officeID)
        {
            ServiceResponse<NationalOffice> response = new();
            NationalOffice? office = await _dbContext.NationalOffice.FindAsync(officeID);
            if (office == null)
            {
                response.Success = false;
                response.Message = "National office not found.";
                response.Status = 404;
                return response;
            }
            response.Success = true;
            response.Status = 200;
            response.Data = office;
            return response;
        }

        public async Task<ServiceResponse> AddNationaloffice(NationalOffice nationalOffice)
        {
            if (string.IsNullOrEmpty(nationalOffice.OfficeName))
                throw new ValidationException(new ErrorResponse("Office name is required"));
            if (string.IsNullOrEmpty(nationalOffice.OfficeCode))
                throw new ValidationException(new ErrorResponse("Office code is required"));

            ServiceResponse response = new();
            // A new office will have an ID of 0, so the helper method will correctly not find a match.
            if (!IsNationalOfficeExist(nationalOffice))
            {
                nationalOffice.IsActive = true;
                _dbContext.Add(nationalOffice);
                await _dbContext.SaveChangesAsync();
                response.Success = true;
                response.Message = "Added successfully";
            }
            else
                throw new ValidationException(new ErrorResponse("National office with the same name or code already exists"));

            return response;
        }

        public async Task<ServiceResponse> UpdateNationaloffice(NationalOffice nationalOffice)
        {
            if (string.IsNullOrEmpty(nationalOffice.OfficeName))
                throw new ValidationException(new ErrorResponse("Office name is required"));

            ServiceResponse response = new();
            NationalOffice? toUpdate = await _dbContext.NationalOffice
                .SingleOrDefaultAsync(o => o.NationalOfficeID == nationalOffice.NationalOfficeID);

            if (toUpdate != null)
            {
                // This call correctly uses the ID to exclude the current office being updated.
                if (!IsNationalOfficeExist(nationalOffice))
                {
                    toUpdate.OfficeName = nationalOffice.OfficeName;
                    toUpdate.OfficeHead = nationalOffice.OfficeHead;
                    toUpdate.OfficeCode = nationalOffice.OfficeCode;
                    toUpdate.IsActive = nationalOffice.IsActive;

                    _dbContext.Entry(toUpdate).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();

                    response.Success = true;
                    response.Message = "Updated successfully";
                }
                else
                {
                    throw new ValidationException(new ErrorResponse("National office with the same name or code already exists"));
                }
            }
            else
            {
                throw new NotFoundException(new ErrorResponse("National office not found"));
            }
            return response;
        }

        public async Task<ServiceResponse> DeleteNationaloffice(int officeID)
        {
            ServiceResponse response = new();
            try
            {
                NationalOffice? office = await _dbContext.NationalOffice.SingleOrDefaultAsync(o => o.NationalOfficeID == officeID);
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
                    throw new NotFoundException(new ErrorResponse("National office not found"));
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency error when deleting national office {officeID}: {ex.Message}");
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

        private bool IsNationalOfficeExist(NationalOffice office)
        {
            // Checks for a duplicate office by name or code, excluding the current office during an edit
               NationalOffice? toCheck = _dbContext.NationalOffice.AsNoTracking()
                .Where(o => (o.OfficeName.Equals(office.OfficeName) || o.OfficeCode.Equals(office.OfficeCode))
                            && o.NationalOfficeID != office.NationalOfficeID)
                .FirstOrDefault();
            return (toCheck != null);
        }
    }
}