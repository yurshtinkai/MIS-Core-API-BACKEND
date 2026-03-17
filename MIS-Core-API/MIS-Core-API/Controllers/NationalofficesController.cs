using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// National Office endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class NationalofficeController : ControllerBase
    {
        private readonly INationalofficeService _nationalofficeService;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="nationalofficeService"></param>
        public NationalofficeController(INationalofficeService nationalofficeService)
        {
            _nationalofficeService = nationalofficeService;
        }

        /// <summary>
        /// Get national office records
        /// </summary>
        /// <returns>list of national offices</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("list")]
        [ProducesResponseType(typeof(ServiceResponse<List<NationalOffice>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNationaloffices()
        {
            return Ok(await _nationalofficeService.GetNationaloffices());
        }

        /// <summary>
        /// Get national office record by ID
        /// </summary>
        /// <param name="id">The ID of the national office to get.</param>
        /// <returns>A single national office record</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("get/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<NationalOffice>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetNationaloffice(int id)
        {
            var response = await _nationalofficeService.GetNationaloffice(id);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return NotFound(response);
            }
        }

        /// <summary>
        /// Add a new national office record
        /// </summary>
        /// <param name="nationalOffice">The national office object to add. Must include OfficeName and OfficeCode.</param>
        /// <returns>add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost("add")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddNationaloffice([FromBody] NationalOffice nationalOffice)
        {
            return Ok(await _nationalofficeService.AddNationaloffice(nationalOffice));
        }

        /// <summary>
        /// Update an existing national office record
        /// </summary>
        /// <param name="nationalOffice">The national office object with updated details. Must include NationalOfficeID, OfficeName, and OfficeCode.</param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut("edit")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateNationaloffice([FromBody] NationalOffice nationalOffice)
        {
            return Ok(await _nationalofficeService.UpdateNationaloffice(nationalOffice));
        }

        /// <summary>
        /// Delete national office record (hard delete)
        /// </summary>
        /// <param name="id">The ID of the national office to delete.</param>
        /// <returns>delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteNationaloffice(int id)
        {
            return Ok(await _nationalofficeService.DeleteNationaloffice(id));
        }
    }
}