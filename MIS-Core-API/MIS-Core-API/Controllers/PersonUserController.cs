using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// PersonUser endpoints for managing employee users
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PersonUserController : ControllerBase
    {
        private readonly IPersonUserService _personUserService;

        public PersonUserController(IPersonUserService personUserService)
        {
            _personUserService = personUserService;
        }

        /// <summary>
        /// Get all person users
        /// </summary>
        /// <returns>List of person users</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ServiceResponse<List<PersonUserVM>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPersonUsers()
        {
            return Ok(await _personUserService.GetAllPersonUsers());
        }

        /// <summary>
        /// Get person user by ID
        /// </summary>
        /// <param name="id">PersonUserID</param>
        /// <returns>Person user details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceResponse<PersonUserVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPersonUser(int id)
        {
            var response = await _personUserService.GetPersonUser(id);
            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        /// <summary>
        /// Create new person user
        /// </summary>
        /// <param name="dto">Create person user data</param>
        /// <returns>Creation status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> CreatePersonUser([FromBody] CreatePersonUserDTO dto)
        {
            return Ok(await _personUserService.CreatePersonUser(dto));
        }

        /// <summary>
        /// Update person user
        /// </summary>
        /// <param name="id">PersonUserID</param>
        /// <param name="dto">Update person user data</param>
        /// <returns>Update status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePersonUser(int id, [FromBody] UpdatePersonUserDTO dto)
        {
            return Ok(await _personUserService.UpdatePersonUser(id, dto));
        }

        /// <summary>
        /// Delete person user (soft delete)
        /// </summary>
        /// <param name="id">PersonUserID</param>
        /// <returns>Delete status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePersonUser(int id)
        {
            return Ok(await _personUserService.DeletePersonUser(id));
        }
    }
}
