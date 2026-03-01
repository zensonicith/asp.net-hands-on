using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Exceptions
{
    public class UnauthorizedAccessExceptionHandler(ILogger<UnauthorizedAccessExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not UnauthorizedAccessException unauthorizedAccessException) return false;
            
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            logger.LogWarning(unauthorizedAccessException, "Unauthorized access attempt.");
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "You have to login to access this resource!",
                Detail = unauthorizedAccessException.Message,
                Extensions = { ["traceId"] = httpContext.TraceIdentifier }
            }, cancellationToken);

            return true;
        }
    }
}
