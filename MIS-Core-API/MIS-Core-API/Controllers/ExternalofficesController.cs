using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// External Office endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ExternalofficesController : ControllerBase
    {
        private readonly IExternalofficeService _externalofficeService;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="externalofficeService"></param>
        public ExternalofficesController(IExternalofficeService externalofficeService)
        {
            _externalofficeService = externalofficeService;
        }

        /// <summary>
        /// Get external office records
        /// </summary>
        /// <returns>list of external offices</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("list")]
        [ProducesResponseType(typeof(ServiceResponse<List<Externaloffice>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetExternaloffices()
        {
            return Ok(await _externalofficeService.GetAllExternalOffices());
        }

        /// <summary>
        /// Get external office record by ID
        /// </summary>
        /// <param name="id">The ID of the external office to get.</param>
        /// <returns>A single external office record</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceResponse<Externaloffice>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExternaloffice(int id)
        {
            var response = await _externalofficeService.GetExternalOfficeById(id);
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
        /// Add a new external office record
        /// </summary>
        /// <param name="externalOffice">The external office object to add. Must include OfficeName, ContactPerson, ContactNo, and EmailAddress.</param>
        /// <returns>add record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPost("add")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AddExternaloffice([FromBody] Externaloffice externalOffice)
        {
            return Ok(await _externalofficeService.AddExternalOffice(externalOffice));
        }

        /// <summary>
        /// Update an existing external office record
        /// </summary>
        /// <param name="externalOffice">The external office object with updated details. Must include ExternalofficeID, OfficeName, and other contact details.</param>
        /// <returns>update record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpPut("edit")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateExternaloffice([FromBody] Externaloffice externalOffice)
        {
            return Ok(await _externalofficeService.UpdateExternalOffice(externalOffice));
        }

        /// <summary>
        /// Delete external office record (hard delete)
        /// </summary>
        /// <param name="id">The ID of the external office to delete.</param>
        /// <returns>delete record status</returns>
        [Authorize(Roles = Roles.SysAdmin)]
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExternaloffice(int id)
        {
            return Ok(await _externalofficeService.DeleteExternalOffice(id));
        }
    }
}
