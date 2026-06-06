namespace Epoch.Core.Common;

/// <summary>
/// Domain-level failure carrying a machine-readable code, a human message and
/// the HTTP status the API should surface. Caught by the API error middleware
/// and rendered into the standard {data,error} envelope.
/// </summary>
public class AppException(string code, string message, int statusCode = 400) : Exception(message)
{
    public string Code { get; } = code;
    public int StatusCode { get; } = statusCode;

    public static AppException Validation(string message) =>
        new(ErrorCodes.ValidationFailed, message, 400);

    public static AppException Unauthorized(string message = "Unauthorized") =>
        new(ErrorCodes.Unauthorized, message, 401);

    public static AppException NotFound(string message = "Not found") =>
        new(ErrorCodes.NotFound, message, 404);
}
