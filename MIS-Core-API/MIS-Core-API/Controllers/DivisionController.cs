using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// Division endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DivisionController : ControllerBase
    {
        private readonly IDivisionService _divisionService;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="divisionService"></param>
        public DivisionController(IDivisionService divisionService)
        {
            _divisionService = divisionService;
        }

        /// <summary>
        /// Get division records
        /// </summary>
        /// <returns>list of divisions</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet(Routes.List)]
        [ProducesResponseType(typeof(ServiceResponse<List<Division>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDivisions()
        {
            return Ok(await _divisionService.GetDivisions());
        }

        /// <summary>
        /// Get a single division record
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A single division record</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet(Routes.Get)]
        [ProducesResponseType(typeof(ServiceResponse<Division>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDivision(int id)
        {
            return Ok(await _divisionService.GetDivision(id));
        }

        /// <summary>
        /// Add division record
        /// </summary>
        /// <param name="division"></param>
        /// <returns>add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost(Routes.Add)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddDivision([FromBody] Division division)
        {
            return Ok(await _divisionService.AddDivision(division));
        }

        /// <summary>
        /// Update division record
        /// </summary>
        /// <param name="division"></param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut(Routes.Edit)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateDivision([FromBody] Division division)
        {
            return Ok(await _divisionService.UpdateDivision(division));
        }

        /// <summary>
        /// Delete division record (soft delete)
        /// </summary>
        /// <param name="id"></param>
        /// <returns>delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete(Routes.Delete)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDivision(int id)
        {
            return Ok(await _divisionService.DeleteDivision(id));
        }
    }
}