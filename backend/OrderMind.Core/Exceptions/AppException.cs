namespace OrderMind.Core.Exceptions;

/// <summary>
/// Throw this from any service to return a clean error to the app.
/// The error middleware turns it into { "error": "message", "details": {} } with the given status code.
/// </summary>
public class AppException : Exception
{
    public int StatusCode { get; }
    public Dictionary<string, string[]> Details { get; }

    public AppException(int statusCode, string message, Dictionary<string, string[]>? details = null)
        : base(message)
    {
        StatusCode = statusCode;
        Details = details ?? new Dictionary<string, string[]>();
    }

    public static AppException BadRequest(string message, Dictionary<string, string[]>? details = null) => new(400, message, details);
    public static AppException Unauthorized(string message) => new(401, message);
    public static AppException Forbidden(string message) => new(403, message);
    public static AppException NotFound(string message) => new(404, message);
    public static AppException Conflict(string message) => new(409, message);
}
