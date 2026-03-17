using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        private readonly IJobRequestService _jobRequestService;
        private readonly MISCoreDBContext _dbContext;

        public DashboardController(IJobRequestService jobRequestService, MISCoreDBContext dbContext)
        {
            _jobRequestService = jobRequestService;
            _dbContext = dbContext;
        }

        [HttpGet("stats")]
        [ProducesResponseType(typeof(ServiceResponse<DashboardStatsVM>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDashboardStats()
        {
            return Ok(await _jobRequestService.GetDashboardStats());
        }

        [HttpGet("user-stats")]
        [ProducesResponseType(typeof(ServiceResponse<UserDashboardStatsVM>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserDashboardStats()
        {
            return Ok(await _jobRequestService.GetUserDashboardStats(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }
    }
}
