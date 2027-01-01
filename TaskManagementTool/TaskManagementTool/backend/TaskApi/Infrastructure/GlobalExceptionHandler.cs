using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace TaskApi.Infrastructure;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken token)
    {
        logger.LogError(ex, "Unhandled error on {Path}", context.Request.Path);
        var status = ex is ArgumentException ? 400 : 500;
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        { Status = status, Title = status == 400 ? ex.Message : "Something went wrong. Please try again." }, token);
        return true;
    }
}
