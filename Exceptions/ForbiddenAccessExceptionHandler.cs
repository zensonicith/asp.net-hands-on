using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Exceptions
{
    public class ForbiddenAccessExceptionHandler(ILogger<ForbiddenAccessExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not UnauthorizedAccessException) return false;

            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            logger.LogWarning(exception, "A forbidden access error occurred.");
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "You do not have permission to access this resource!",
                Detail = exception.Message
            }, cancellationToken);

            return true;
        }
    }
}
