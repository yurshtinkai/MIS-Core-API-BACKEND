using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using ValidationException = MIS_Core_API.Utilities.Exceptions.ValidationException;

namespace MIS_Core_API
{
    public class ExceptionHandlingMiddleware
    {
        public RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ILogger<ExceptionHandlingMiddleware> logger)
        {
            try
            {
                await _next(context);
            }
            catch (BaseException ex)
            {
                await HandleExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, logger);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, BaseException ex)
        {
            HttpStatusCode code = HttpStatusCode.InternalServerError;
            switch (ex)
            {
                case NotFoundException _:
                    code = HttpStatusCode.NotFound;
                    break;
                case ForbiddenException _:
                    code = HttpStatusCode.Forbidden;
                    break;
                case UnauthorizedException _:
                    code = HttpStatusCode.Unauthorized;
                    break;
                case BadRequestException _:
                    code = HttpStatusCode.BadRequest;
                    break;
                case ValidationException _:
                    code = HttpStatusCode.UnprocessableEntity;
                    break;
                case BusinessException _:
                    code = HttpStatusCode.InternalServerError;
                    break;
            }

            var result = string.Empty;
            if (!string.IsNullOrEmpty(ex.Message))
            {
                result = JsonConvert.SerializeObject(ex.ErrorResponse, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    Formatting = Formatting.Indented
                });
            }
            //handle HTTP response if it has already started
            if (!context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)code;
                await context.Response.WriteAsync(result);
            }
            else
                await context.Response.WriteAsync(string.Empty);
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex, ILogger<ExceptionHandlingMiddleware> logger)
        {
            var errorReferenceKey = Guid.NewGuid().ToString();
            string baseMessage = ex.Message ?? "An unhandled exception has occurred";
            var result = new ErrorResponse(baseMessage, errorReferenceKey);
            var resultString = JsonConvert.SerializeObject(result, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.Indented
            });
            logger.LogError(ex, $"{baseMessage} - {result.ReferenceKey}");
            //handle HTTP response if it has already started
            if (!context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsync(resultString);
            }
            else
                await context.Response.WriteAsync(string.Empty);
        }
    }
}