using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{   
    public class DivisionService : IDivisionService
    {
        private readonly MISCoreDBContext _dbContext;

        public DivisionService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<List<Division>>> GetDivisions()
        {
            List<Division> divisions = await _dbContext.Division.ToListAsync();
            return new ServiceResponse<List<Division>>
            {
                Success = true,
                Status = 200,
                Data = divisions
            };
        }

        public async Task<ServiceResponse<Division>> GetDivision(int divisionID)
        {
            ServiceResponse<Division> response = new();
            Division? division = await _dbContext.Division.FindAsync(divisionID);

            if (division == null)
            {
                throw new NotFoundException(new ErrorResponse("Division not found."));
            }

            response.Success = true;
            response.Status = 200;
            response.Data = division;
            return response;
        }

        public async Task<ServiceResponse> AddDivision(Division division)
        {
            if (string.IsNullOrEmpty(division.DivisionName))
                throw new ValidationException(new ErrorResponse("Division name is required."));

            if (IsDivisionExist(division))
                throw new ValidationException(new ErrorResponse("A division with the same name already exists in this department."));

            division.IsActive = true;
            _dbContext.Division.Add(division);
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse { Success = true, Message = "Added successfully." };
        }

        public async Task<ServiceResponse> UpdateDivision(Division division)
        {
            if (string.IsNullOrEmpty(division.DivisionName))
                throw new ValidationException(new ErrorResponse("Division name is required."));

            Division? toUpdate = await _dbContext.Division.SingleOrDefaultAsync(d => d.DivisionID == division.DivisionID);

            if (toUpdate == null)
            {
                throw new NotFoundException(new ErrorResponse("Division not found."));
            }

            if (IsDivisionExist(division))
            {
                throw new ValidationException(new ErrorResponse("A division with the same name already exists in this department."));
            }

            toUpdate.DivisionName = division.DivisionName;
            toUpdate.DivisionHead = division.DivisionHead;
            toUpdate.IsActive = division.IsActive;
            toUpdate.DepartmentID = division.DepartmentID;

            _dbContext.Entry(toUpdate).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse { Success = true, Message = "Updated successfully." };
        }

        public async Task<ServiceResponse> DeleteDivision(int divisionID)
        {
            Division? division = await _dbContext.Division.SingleOrDefaultAsync(d => d.DivisionID == divisionID);

            if (division == null)
            {
                throw new NotFoundException(new ErrorResponse("Division not found."));
            }

            _dbContext.Division.Remove(division);
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse { Success = true, Message = "Deleted successfully." };
        }

        private bool IsDivisionExist(Division division)
        {
            Division? toCheck = _dbContext.Division.AsNoTracking()
              .Where(d => d.DivisionID != division.DivisionID &&
                    d.DivisionName.Equals(division.DivisionName) &&
                    d.DepartmentID == division.DepartmentID)
              .FirstOrDefault();

            return toCheck != null;
        }
    }
}
