// File: backend/OrderMind.Core/DTOs/Common/PagedResult.cs
// Project rule: every list endpoint returns {items, total, page}.
//   items = this page's records, total = how many match in all pages, page = page number.

namespace OrderMind.Core.DTOs.Common;

public record PagedResult<T>(T[] Items, int Total, int Page);
