using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly MISCoreDBContext _dbContext;

        public SchoolService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<List<School>>> GetSchools()
        {
            List<School> schools = await _dbContext.School.ToListAsync();
            ServiceResponse<List<School>> response = new()
            {
                Success = true,
                Status = 200,
                Data = schools
            };
            return response;
        }

        public async Task<ServiceResponse<School>> GetSchool(int schoolID)
        {
            ServiceResponse<School> response = new();
            School? school = await _dbContext.School.FindAsync(schoolID);
            if (school == null)
            {
                response.Success = false;
                response.Message = "School not found.";
                response.Status = 404;
                return response;
            }
            response.Success = true;
            response.Status = 200;
            response.Data = school;
            return response;
        }

        public async Task<ServiceResponse> AddSchool(School school)
        {
            if (string.IsNullOrEmpty(school.SchoolName))
                throw new ValidationException(new ErrorResponse("School name is required"));
            if (string.IsNullOrEmpty(school.SchoolCode))
                throw new ValidationException(new ErrorResponse("School code is required"));

            ServiceResponse response = new();
            if (!IsSchoolExist(school))
            {
                school.IsActive = true;
                _dbContext.Add(school);
                await _dbContext.SaveChangesAsync();
                response.Success = true;
                response.Message = "Added successfully";
            }
            else
                throw new ValidationException(new ErrorResponse("School with the same name or code already exists"));

            return response;
        }

        public async Task<ServiceResponse> UpdateSchool(School school)
        {
            if (string.IsNullOrEmpty(school.SchoolName))
                throw new ValidationException(new ErrorResponse("School name is required"));
            if (string.IsNullOrEmpty(school.SchoolCode))
                throw new ValidationException(new ErrorResponse("School code is required"));

            ServiceResponse response = new();
            School? toUpdate = await _dbContext.School
              .SingleOrDefaultAsync(s => s.SchoolID == school.SchoolID);

            if (toUpdate != null)
            {
                if (!IsSchoolExist(school))
                {
                    toUpdate.SchoolName = school.SchoolName;
                    toUpdate.SchoolCode = school.SchoolCode;
                    toUpdate.ContactPerson = school.ContactPerson;
                    toUpdate.ContactNo = school.ContactNo;
                    toUpdate.EmailAddress = school.EmailAddress;
                    toUpdate.IsActive = school.IsActive;

                    _dbContext.Entry(toUpdate).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();

                    response.Success = true;
                    response.Message = "Updated successfully";
                }
                else
                {
                    throw new ValidationException(new ErrorResponse("School with the same name or code already exists"));
                }
            }
            else
            {
                throw new NotFoundException(new ErrorResponse("School not found"));
            }
            return response;
        }

        public async Task<ServiceResponse> DeleteSchool(int schoolID)
        {
            ServiceResponse response = new();
            try
            {
                School? school = await _dbContext.School.SingleOrDefaultAsync(s => s.SchoolID == schoolID);
                if (school != null)
                {
                    _dbContext.School.Remove(school);
                    await _dbContext.SaveChangesAsync();
                    response.Success = true;
                    response.Message = "Hard deleted successfully";
                }
                else
                {
                    throw new NotFoundException(new ErrorResponse("School not found"));
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred: {ex.Message}";
            }
            return response;
        }

        // Helper methods

        private bool IsSchoolExist(School school)
        {
            School? toCheck = _dbContext.School.AsNoTracking()
              .Where(s => (s.SchoolName.Equals(school.SchoolName) || s.SchoolCode.Equals(school.SchoolCode))
                    && s.SchoolID != school.SchoolID)
              .FirstOrDefault();
            return (toCheck != null);
        }
    }
}
