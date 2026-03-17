using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly MISCoreDBContext _dbContext;

        public NotificationController(INotificationService notificationService, MISCoreDBContext dbContext)
        {
            _notificationService = notificationService;
            _dbContext = dbContext;
        }

        [HttpGet("my-notifications")]
        [ProducesResponseType(typeof(ServiceResponse<List<NotificationVM>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyNotifications([FromQuery] bool unreadOnly = false)
        {
            return Ok(await _notificationService.GetUserNotifications(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext), unreadOnly));
        }

        [HttpGet("unread-count")]
        [ProducesResponseType(typeof(ServiceResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUnreadCount()
        {
            return Ok(await _notificationService.GetUnreadCount(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceResponse<NotificationVM>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            return Ok(await _notificationService.GetNotificationById(id, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        [HttpPost("create")]
        [Authorize(Roles = "sysAdmin,itHead")]
        [ProducesResponseType(typeof(ServiceResponse<NotificationVM>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationDTO dto)
        {
            dto.SenderPersonUserID = TokenHelper.GetPersonUserIDFromClaims(User, _dbContext);
            return Ok(await _notificationService.CreateNotification(dto));
        }

        [HttpPut("{id}/mark-read")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            return Ok(await _notificationService.MarkAsRead(id, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        [HttpPut("mark-all-read")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkAllAsRead()
        {
            return Ok(await _notificationService.MarkAllAsRead(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            return Ok(await _notificationService.DeleteNotification(id, TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }
    }
}
