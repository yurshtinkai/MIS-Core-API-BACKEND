using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class RoleService : IRoleService
    {
        private readonly MISCoreDBContext _dbContext;

        public RoleService(MISCoreDBContext context)
        {
            _dbContext = context;
        }

        public async Task<ServiceResponse<List<Role>>> GetRoles()
        {
            List<Role> roles = [];
            await Task.Run(() =>
            {
                roles = _dbContext.Role.Where(r => r.IsActive == true).ToList();
            });
                
            ServiceResponse<List<Role>> response = new()
            {
                Success = true,
                Status = 200,
                Data = roles
            };

            return response;
        }

        public async Task<ServiceResponse> AddRole(Role role)
        {           
            if (string.IsNullOrEmpty(role.RoleName))
                throw new ValidationException(new ErrorResponse("Role name is required"));
            else if (string.IsNullOrEmpty(role.RoleCode))
                throw new ValidationException(new ErrorResponse("Role code is required"));
            else
            {
                ServiceResponse response = new();
                await Task.Run(() =>
                {
                    if (!IsRoleExist(role))
                    {
                        role.IsActive = true;
                        _dbContext.Add(role);
                        _dbContext.SaveChanges();
                        response.Success = true;
                        response.Message = "Added successfully";                    
                    }
                    else
                        throw new ValidationException(new ErrorResponse("Role already existing"));
                });

                return response;
            }
        }

        public async Task<ServiceResponse> UpdateRole(Role role)
        {
            if (string.IsNullOrEmpty(role.RoleName))
                throw new ValidationException(new ErrorResponse("Role name is required"));
            else if (string.IsNullOrEmpty(role.RoleCode))
                throw new ValidationException(new ErrorResponse("Role code is required"));
            else
            {
                ServiceResponse response = new();
                await Task.Run(() =>
                {
                    if (IsRoleExist(role.RoleID))
                    {
                        //get specific role record
                        Role toUpdate = _dbContext.Role.AsNoTracking().Where(r => r.RoleID == role.RoleID).First();
                        //update specific fields
                        toUpdate.RoleName = role.RoleName;
                        toUpdate.RoleCode = role.RoleCode;
                        _dbContext.Entry(toUpdate).State = EntityState.Modified;
                        _dbContext.SaveChanges();
                        response.Success = true;
                        response.Message = "Updated successfully";                        
                    }
                    else
                        throw new NotFoundException(new ErrorResponse("Role not existing"));
                });

                return response;
            }
        }

        public async Task<ServiceResponse> UpdateRole(int roleID, bool status)
        {
            ServiceResponse response = new();
            await Task.Run(() =>
            {
                if (IsRoleExist(roleID))
                {
                    //get specific role record
                    Role role = _dbContext.Role.AsNoTracking().Where(r => r.RoleID == roleID).First();
                    role.IsActive = status;
                    _dbContext.Entry(role).State = EntityState.Modified;
                    _dbContext.SaveChanges();
                    response.Success = true;
                    response.Message = "Deactivated successfully";
                }
                else
                    throw new NotFoundException(new ErrorResponse("Role not existing"));
            });

            return response;
        }

        public async Task<ServiceResponse> DeleteRole(int roleID)
        {
            ServiceResponse response = new();
            await Task.Run(() =>
            {
                if (IsRoleExist(roleID))
                {
                    //get specific role record
                    Role role = _dbContext.Role.AsNoTracking().Where(r => r.RoleID == roleID).First();
                    _dbContext.Entry(role).State = EntityState.Deleted;
                    _dbContext.SaveChanges();
                    response.Success = true;
                    response.Message = "Deleted successfully";
                    return response;
                }
                else
                    throw new NotFoundException(new ErrorResponse("Role not existing"));
            });

            return response;
        }

        private bool IsRoleExist(int roleID)
        {
            //tracking of IDs are not required when retrieving records
            Role? toCheck = _dbContext.Role.AsNoTracking().Where(r => r.RoleID == roleID).SingleOrDefault();
            return (toCheck != null);
        }

        private bool IsRoleExist(Role role)
        {
            //tracking of IDs are not required when retrieving records
            Role? toCheck = _dbContext.Role.AsNoTracking().Where(r => r.RoleName.Equals(role.RoleName) || r.RoleCode.Equals(role.RoleCode)).SingleOrDefault();
            return (toCheck != null);
        }
    }
}