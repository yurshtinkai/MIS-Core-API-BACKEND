using Microsoft.IdentityModel.Tokens;
using MIS_Core_API.Models;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MIS_Core_API.Helpers
{
    public static class AccessTokenHelper
    {
        public static string GenerateToken(User user, UserRole userRole, string secretKey, int expireDays, int? personUserID = null)
        {
            string generatedToken = string.Empty;
            if (userRole != null)
            {
                JwtSecurityTokenHandler tokenHandler = new();
                byte[] key = Encoding.ASCII.GetBytes(secretKey);
                
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new(ClaimTypes.Name, user.Username.ToString()),
                    new(ClaimTypes.Role, userRole.Role?.RoleCode ?? throw new NotFoundException(new ErrorResponse("Role name not existing")))
                };
                
                // Add PersonUserID if provided
                if (personUserID.HasValue)
                {
                    claims.Add(new Claim("PersonUserID", personUserID.Value.ToString()));
                }
                
                SecurityTokenDescriptor tokenDescriptor = new()
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddDays(expireDays),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
                generatedToken = tokenHandler.WriteToken(token);
            }
            else
                throw new NotFoundException(new ErrorResponse("Invalid account details"));

            return generatedToken;
        }

        public static bool ValidateAccessToken(string token, string secretKey)
        {
            JwtSecurityTokenHandler tokenHandler = new();
            byte[] key = Encoding.UTF8.GetBytes(secretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };

            try
            {
                tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                return true;
            }
            catch (SecurityTokenValidationException ex)
            {
                //handle validation errors (e.g. expired token, invalid signature)
                throw new UnauthorizedException(new ErrorResponse("Access validation failed: "+ex.Message));
            }
            catch (Exception ex)
            {
                //handle other potential errors
                throw new UnauthorizedException(new ErrorResponse("Access validation failed: " + ex.Message));
            }
        }
    }
}