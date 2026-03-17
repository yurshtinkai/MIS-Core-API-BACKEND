using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly MISCoreDBContext _dbContext;

        public async Task<ServiceResponse<List<Department>>> GetDepartments()
        {
            List<Department> departments = await _dbContext.Department.ToListAsync();

            ServiceResponse<List<Department>> response = new()
            {
                Success = true,
                Status = 200,
                Data = departments
            };

            return response;
        }

        public DepartmentService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<Department>> GetDepartment(int departmentID)
        {
            ServiceResponse<Department> response = new();

            Department? department = await _dbContext.Department.FindAsync(departmentID);

            if (department == null)
            {
                response.Success = false;
                response.Message = "Department not found.";
                response.Status = 404;
                return response;
            }

            response.Success = true;
            response.Status = 200;
            response.Data = department;

            return response;
        }

        public async Task<ServiceResponse> AddDepartment(Department department)
        {
            if (string.IsNullOrEmpty(department.DepartmentName))
                throw new ValidationException(new ErrorResponse("Department name is required"));
            if (string.IsNullOrEmpty(department.DepartmentCode))
                throw new ValidationException(new ErrorResponse("Department code is required"));

            ServiceResponse response = new();


            if (!IsDepartmentExist(department))
            {
                department.IsActive = true;
                _dbContext.Add(department);
                await _dbContext.SaveChangesAsync();
                response.Success = true;
                response.Message = "Added successfully";
            }
            else
                throw new ValidationException(new ErrorResponse("Department already exists"));

            return response;
        }

        public async Task<ServiceResponse> UpdateDepartment(Department department)
        {
            if (string.IsNullOrEmpty(department.DepartmentName))
                throw new ValidationException(new ErrorResponse("Department name is required"));

            ServiceResponse response = new();

            // Find the existing department asynchronously
            Department? toUpdate = await _dbContext.Department
                .SingleOrDefaultAsync(d => d.DepartmentID == department.DepartmentID);

            if (toUpdate != null)
            {
                toUpdate.DepartmentName = department.DepartmentName;
                toUpdate.DepartmentHead = department.DepartmentHead;
                toUpdate.DepartmentCode = department.DepartmentCode;
                toUpdate.IsActive = department.IsActive; // Added to update the active status

                _dbContext.Entry(toUpdate).State = EntityState.Modified;

                await _dbContext.SaveChangesAsync();
                response.Success = true;
                response.Message = "Updated successfully";
            }
            else
            {
                throw new NotFoundException(new ErrorResponse("Department not found"));
            }

            return response;
        }

        public async Task<ServiceResponse> DeleteDepartment(int departmentID)
        {
            ServiceResponse response = new();

            try
            {
                // Find the existing department asynchronously
                Department? department = await _dbContext.Department.SingleOrDefaultAsync(d => d.DepartmentID == departmentID);

                if (department != null)
                {
                    // Performing a hard delete by removing the entity from the database context.
                    _dbContext.Department.Remove(department);
                    await _dbContext.SaveChangesAsync(); // Save the changes asynchronously
                    response.Success = true;
                    response.Message = "Deleted successfully";
                }
                else
                {
                    throw new NotFoundException(new ErrorResponse("Department not found"));
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log the exception for debugging.
                Console.WriteLine($"Concurrency error when deleting department {departmentID}: {ex.Message}");
                // Handle the case where the record was already deleted.
                response.Success = true;
                response.Message = "Deleted successfully";
            }
            catch (Exception ex)
            {
                // Handle other exceptions.
                response.Success = false;
                response.Message = $"An error occurred: {ex.Message}";
            }

            return response;
        }

        // Helper methods
        private bool IsDepartmentExist(int departmentID)
        {   
            Department? toCheck = _dbContext.Department.AsNoTracking().Where(d => d.DepartmentID == departmentID).SingleOrDefault();
            return (toCheck != null);
        }

        private bool IsDepartmentExist(Department department)
        {
            Department? toCheck = _dbContext.Department.AsNoTracking().Where(d => d.DepartmentName.Equals(department.DepartmentName) || d.DepartmentCode.Equals(department.DepartmentCode)).SingleOrDefault();
            return (toCheck != null);
        }
    }
}
