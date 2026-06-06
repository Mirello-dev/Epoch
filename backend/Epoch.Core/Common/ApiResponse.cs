namespace Epoch.Core.Common;

/// <summary>
/// Single response envelope used by every endpoint. Exactly one of
/// <see cref="Data"/> or <see cref="Error"/> is populated.
/// </summary>
public class ApiResponse<T>
{
    public T? Data { get; init; }
    public ApiError? Error { get; init; }

    public static ApiResponse<T> Ok(T data) => new() { Data = data };

    public static ApiResponse<T> Fail(string code, string message) =>
        new() { Error = new ApiError { Code = code, Message = message } };
}

public class ApiError
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}
