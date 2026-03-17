using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;
using System.Security.Claims;

namespace MIS_Core_API.Controllers
{
    /// <summary>
    /// User endpoints
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly MISCoreDBContext _dbContext;

        /// <summary>
        /// primary controller constructor
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="dbContext"></param>
        public UserController(IUserService userService, MISCoreDBContext dbContext)
        {
            _userService = userService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Authenticate user
        /// </summary>
        /// <param name="loginData"></param>
        /// <returns>authenticated user view model</returns>
        [AllowAnonymous]
        [HttpPost(Routes.Authenticate)]
        [ProducesResponseType(typeof(ServiceResponse<LoginUserVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AuthenticateUser([FromBody] LoginDTO loginData)
        {
            return Ok(await _userService.AuthenticateUser(loginData));
        }

        /// <summary>
        /// Get current user's profile
        /// </summary>
        [HttpGet("Profile")]
        [ProducesResponseType(typeof(ServiceResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProfile()
        {
            return Ok(await _userService.GetUserProfile(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext)));
        }

        /// <summary>
        /// Update current user's profile
        /// </summary>
        [HttpPut("Profile")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDTO updateData)
        {
            return Ok(await _userService.UpdateUserProfile(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext), updateData));
        }

        /// <summary>
        /// Change password
        /// </summary>
        [HttpPut("ChangePassword")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO passwordData)
        {
            return Ok(await _userService.ChangeUserPassword(TokenHelper.GetUserIDFromClaims(User), passwordData));
        }

        /// <summary>
        /// Upload profile photo
        /// </summary>
        [HttpPost("UploadPhoto")]
        [ProducesResponseType(typeof(ServiceResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            return Ok(await _userService.UploadProfilePhoto(TokenHelper.GetPersonUserIDFromClaims(User, _dbContext), file));
        }
    }
}