using Microsoft.Extensions.Primitives;
using MIS_Core_API.Helpers;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API
{
    public class AccesTokenValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;

        public AccesTokenValidationMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            //check if the request path is not for user authentication endpoint
            if (httpContext.Request.Path.Value != null && !httpContext.Request.Path.Value.Contains("/api/user/auth", StringComparison.CurrentCultureIgnoreCase))
            {
                if (httpContext.Request.Headers.TryGetValue("Authorization", out StringValues value))
                {
                    string authorizationHeader = value.ToString();
                    if (authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        //get access token
                        string jwtToken = authorizationHeader.Substring("Bearer ".Length).Trim();
                        //validate access token
                        try
                        {
                            string secretKey = _config.GetSection("AppSettings:Secret").Value ?? string.Empty;
                            if (!AccessTokenHelper.ValidateAccessToken(jwtToken, secretKey))
                            {
                                //token validation failed, handle unauthorized access
                                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                                await httpContext.Response.WriteAsync("{\"error\":\"Unauthorized access. Please provide appropriate user access or credentials.\"}");
                            }
                        }
                        catch (UnauthorizedException)
                        {
                            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await httpContext.Response.WriteAsync("{\"error\":\"Unauthorized access. Please provide appropriate user access or credentials.\"}");
                        }
                    }
                    else
                    {
                        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await httpContext.Response.WriteAsync("{\"error\":\"Unauthorized access. Please provide appropriate user access or credentials.\"}");
                    }
                }
                else
                {
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await httpContext.Response.WriteAsync("{\"error\":\"Unauthorized access. Please provide appropriate user access or credentials.\"}");
                }
            }
           
            try
            {
                //continue processing the request
                await _next(httpContext);
            }
            catch (Exception)
            {
                //handle HTTP response if it has already started
                if (!httpContext.Response.HasStarted)
                {
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await httpContext.Response.WriteAsync("{\"error\":\"Server error. Unable to process request.\"}");
                }
                else
                    await httpContext.Response.WriteAsync(string.Empty);
            }
        }
    }
}