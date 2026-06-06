using Epoch.Core.Common;

namespace Epoch.Api.Middleware;

/// <summary>
/// Converts thrown <see cref="AppException"/>s (and any unexpected errors) into
/// the standard {data,error} envelope so endpoints never leak raw exceptions.
/// </summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            await WriteError(context, ex.StatusCode, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception processing {Path}", context.Request.Path);
            await WriteError(context, 500, ErrorCodes.InternalError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteError(HttpContext context, int status, string code, string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(code, message));
    }
}
