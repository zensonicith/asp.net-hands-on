using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Exceptions
{
    public class BadRequestExceptionHandler(ILogger<BadRequestExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not CustomExceptions.BadRequestException) return false;

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            logger.LogWarning(exception, "A bad request error occurred.");
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid validtation fields!",
                Detail = exception.Message
            }, cancellationToken);

            return true;
        }
    }
}
