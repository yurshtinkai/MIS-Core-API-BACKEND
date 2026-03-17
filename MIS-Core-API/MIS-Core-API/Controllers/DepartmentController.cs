using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// Department endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="departmentService"></param>
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Get department records
        /// </summary>
        /// <returns>list of departments</returns>
        [HttpGet("list")]
        [ProducesResponseType(typeof(ServiceResponse<List<Department>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDepartments()
        {
            return Ok(await _departmentService.GetDepartments());
        }

        /// <summary>
        /// Get department record by ID
        /// </summary>
        /// <param name="id">The ID of the department to get.</param>
        /// <returns>A single department record</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("get/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<Department>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var response = await _departmentService.GetDepartment(id);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                // Return a 404 Not Found status if the department doesn't exist.
                return NotFound(response);
            }
        }

        /// <summary>
        /// Add a new department record
        /// </summary>
        /// <param name="department">The department object to add. Must include DepartmentName, DepartmentCode, and DepartmentHead.</param>
        /// <returns>add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost("add")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddDepartment([FromBody] Department department)
        {
            return Ok(await _departmentService.AddDepartment(department));
        }

        /// <summary>
        /// Update an existing department record
        /// </summary>
        /// <param name="department">The department object with updated details. Must include DepartmentID, DepartmentName, DepartmentCode, and DepartmentHead.</param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut("edit")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateDepartment([FromBody] Department department)
        {
            return Ok(await _departmentService.UpdateDepartment(department));
        }

        /// <summary>
        /// Delete department record (soft delete)
        /// </summary>
        /// <param name="id">The ID of the department to delete.</param>
        /// <returns>delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete("delete/{id}")] 
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            return Ok(await _departmentService.DeleteDepartment(id));
        }
    }
}