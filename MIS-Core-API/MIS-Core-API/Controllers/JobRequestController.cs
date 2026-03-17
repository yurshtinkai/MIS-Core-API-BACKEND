using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;
using System.Security.Claims;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// Job Request Management endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class JobRequestController : ControllerBase
    {
        private readonly IJobRequestService _jobRequestService;
        private readonly MISCoreDBContext _dbContext;

        public JobRequestController(IJobRequestService jobRequestService, MISCoreDBContext dbContext)
        {
            _jobRequestService = jobRequestService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Get all job requests with optional filters
        /// </summary>
        [HttpGet(Routes.List)]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestVM>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllJobRequests(
            [FromQuery] string? status = null,
            [FromQuery] int? priorityID = null,
            [FromQuery] int? categoryID = null,
            [FromQuery] int? departmentID = null)
        {
            return Ok(await _jobRequestService.GetAllJobRequests(status, priorityID, categoryID, departmentID));
        }

        /// <summary>
        /// Get current user's job requests
        /// </summary>
        [HttpGet("my-requests")]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestVM>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyJobRequests()
        {
            return Ok(await _jobRequestService.GetMyJobRequests(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Get single job request by ID
        /// </summary>
        [HttpGet(Routes.Get)]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetJobRequestById(int id)
        {
            return Ok(await _jobRequestService.GetJobRequestById(id));
        }

        /// <summary>
        /// Create new job request
        /// </summary>
        [HttpPost("create")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateJobRequest([FromBody] CreateJobRequestDTO dto)
        {
            return Ok(await _jobRequestService.CreateJobRequest(dto, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Update job request
        /// </summary>
        [HttpPut("update/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateJobRequest(int id, [FromBody] UpdateJobRequestDTO dto)
        {
            return Ok(await _jobRequestService.UpdateJobRequest(id, dto));
        }

        /// <summary>
        /// Assign job request to IT staff
        /// </summary>
        [HttpPut("assign/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignJobRequest(int id, [FromBody] AssignJobRequestDTO dto)
        {
            return Ok(await _jobRequestService.AssignJobRequest(id, dto));
        }

        /// <summary>
        /// Update job request status
        /// </summary>
        [HttpPut("status/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateJobRequestStatus(int id, [FromBody] UpdateJobRequestStatusDTO dto)
        {
            return Ok(await _jobRequestService.UpdateJobRequestStatus(id, dto, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Delete job request
        /// </summary>
        [HttpDelete(Routes.Delete)]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteJobRequest(int id)
        {
            return Ok(await _jobRequestService.DeleteJobRequest(id));
        }

        /// <summary>
        /// Get pending approvals
        /// </summary>
        [HttpGet("pending-approvals")]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestVM>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingApprovals()
        {
            return Ok(await _jobRequestService.GetPendingApprovals());
        }

        /// <summary>
        /// Approve job request
        /// </summary>
        [HttpPost("approve/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ApproveJobRequest(int id, [FromBody] ApproveRejectJobRequestDTO dto)
        {
            return Ok(await _jobRequestService.ApproveJobRequest(id, dto, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Reject job request
        /// </summary>
        [HttpPost("reject/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<JobRequestVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RejectJobRequest(int id, [FromBody] ApproveRejectJobRequestDTO dto)
        {
            return Ok(await _jobRequestService.RejectJobRequest(id, dto, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Upload attachment for job request
        /// </summary>
        [HttpPost("upload/{id}")]
        [ProducesResponseType(typeof(ServiceResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadAttachment(int id, IFormFile file)
        {
            return Ok(await _jobRequestService.UploadAttachment(id, file));
        }

        /// <summary>
        /// Get job request categories
        /// </summary>
        [AllowAnonymous]
        [HttpGet("categories")]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestCategory>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await _jobRequestService.GetCategories());
        }

        /// <summary>
        /// Get job request priorities
        /// </summary>
        [AllowAnonymous]
        [HttpGet("priorities")]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestPriority>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPriorities()
        {
            return Ok(await _jobRequestService.GetPriorities());
        }

        /// <summary>
        /// Get job request statuses
        /// </summary>
        [AllowAnonymous]
        [HttpGet("statuses")]
        [ProducesResponseType(typeof(ServiceResponse<List<JobRequestStatus>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatuses()
        {
            return Ok(await _jobRequestService.GetStatuses());
        }
    }
}
