// File: backend/OrderMind.Core/Common/AppExceptions.cs
// Owner: Mehreen
// Services throw these. ErrorHandlingMiddleware (in the Api project) turns them into
// the project's error format {"error": "...", "details": {}} with the right status code.

namespace OrderMind.Core.Common;

// 400 Bad Request: the input is wrong. Details say which field and why.
public class ValidationFailedException : Exception
{
    public IReadOnlyDictionary<string, string[]> Details { get; }

    public ValidationFailedException(string message, IReadOnlyDictionary<string, string[]> details)
        : base(message)
    {
        Details = details;
    }
}

// 404 Not Found: the record does not exist (or belongs to another business).
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

// 409 Conflict: the request is valid but clashes with the current data.
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
