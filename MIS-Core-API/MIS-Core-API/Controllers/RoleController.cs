using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// Role endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="roleService"></param>
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        /// <summary>
        /// Get role records
        /// </summary>
        /// <returns>list of roles</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet(Routes.List)]
        [ProducesResponseType(typeof(ServiceResponse<List<Role>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRoles()
        {
            return Ok(await _roleService.GetRoles());
        }
              
        /// <summary>
        /// Add role record
        /// </summary>
        /// <param name="role"></param>
        /// <returns>add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost(Routes.Add)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddRole([FromBody] Role role)
        {
            return Ok(await _roleService.AddRole(role));
        }

        /// <summary>
        /// Update role record
        /// </summary>
        /// <param name="role"></param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut(Routes.Edit)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateRole([FromBody] Role role)
        {
            return Ok(await _roleService.UpdateRole(role));
        }

        /// <summary>
        /// Update role status record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut(Routes.Status)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRole(int id, [FromForm] bool status)
        {
            return Ok(await _roleService.UpdateRole(id, status));
        }

        /// <summary>
        /// Delete role record
        /// </summary>
        /// <param name="id"></param>
        /// <returns>delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete(Routes.Delete)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRole(int id)
        {
            return Ok(await _roleService.DeleteRole(id));
        }
    }
}