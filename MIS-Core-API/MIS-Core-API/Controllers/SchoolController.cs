using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// School endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _schoolService;

        /// <summary>
        /// Primary controller constructor
        /// </summary>
        /// <param name="schoolService"></param>
        public SchoolController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        /// <summary>
        /// Get all school records
        /// </summary>
        /// <returns>List of schools</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("list")]
        [ProducesResponseType(typeof(ServiceResponse<List<School>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchools()
        {
            return Ok(await _schoolService.GetSchools());
        }

        /// <summary>
        /// Get a school record by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>School record</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("get/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<School>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSchool(int id)
        {
            return Ok(await _schoolService.GetSchool(id));
        }

        /// <summary>
        /// Add a new school record
        /// </summary>
        /// <param name="school"></param>
        /// <returns>Add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost("add")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddSchool([FromBody] School school)
        {
            return Ok(await _schoolService.AddSchool(school));
        }

        /// <summary>
        /// Update an existing school record
        /// </summary>
        /// <param name="school"></param>
        /// <returns>Update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut("edit")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateSchool([FromBody] School school)
        {
            return Ok(await _schoolService.UpdateSchool(school));
        }

        /// <summary>
        /// Delete a school record
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            return Ok(await _schoolService.DeleteSchool(id));
        }
    }
}
