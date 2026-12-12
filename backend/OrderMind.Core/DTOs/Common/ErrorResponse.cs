// File: backend/OrderMind.Core/DTOs/Common/ErrorResponse.cs
// Project rule: every error returns {"error": "message", "details": {}}.

namespace OrderMind.Core.DTOs.Common;

public record ErrorResponse(string Error, IReadOnlyDictionary<string, string[]> Details);
