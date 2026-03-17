using MIS_Core_API.DB;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;
using System.Security.Claims;

namespace MIS_Core_API.Helpers
{
    public static class TokenHelper
    {
        public static int GetPersonUserIDFromClaims(ClaimsPrincipal user, MISCoreDBContext dbContext)
        {
            // Try to get PersonUserID from token claim (new tokens)
            var personUserIdClaim = user.FindFirst("PersonUserID")?.Value;
            if (int.TryParse(personUserIdClaim, out int personUserId))
            {
                return personUserId;
            }

            // Fallback: Get PersonUserID from database using UserID (for old tokens)
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var personUser = dbContext.PersonUser
                    .FirstOrDefault(pu => pu.UserID == userId);

                if (personUser != null)
                {
                    return personUser.PersonUserID;
                }
            }

            throw new UnauthorizedException(new ErrorResponse("Unable to identify user"));
        }

        public static int GetUserIDFromClaims(ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }

            throw new UnauthorizedException(new ErrorResponse("Invalid user"));
        }
    }
}
