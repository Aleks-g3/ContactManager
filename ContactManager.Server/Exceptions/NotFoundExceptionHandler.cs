using ContactManager.Server.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace ContactManager.Server.Exceptions;

public sealed class NotFoundExceptionHandler(ILogger<NotFoundExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not NotFoundException)
            return false;

        logger.LogWarning(exception, "Resource not found: {Path}", httpContext.Request.Path);

        await Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found",
            detail: exception.Message,
            instance: httpContext.Request.Path)
            .ExecuteAsync(httpContext);

        return true;
    }
}
