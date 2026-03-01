using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Exceptions.CustomExceptions;
using Serilog;

namespace MyWebApi.Exceptions
{
    public class NotFoundExceptionHandler(ILogger<NotFoundExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not NotFoundException) return false;

            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            logger.LogWarning(exception, "Resource not found!");
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Resource not found!",
                Detail = exception.Message
            }, cancellationToken);

            return true;
        }
    }
}
