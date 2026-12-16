using Microsoft.AspNetCore.Mvc;
using OrderMind.Infrastructure.Services;

namespace OrderMind.Api.Controllers;

public sealed record ParseOrderRequest(string OrderText);

[ApiController]
[Route("api/ai")]
public sealed class AiOrderPipelineController(OrderParsingPipelineService pipeline) : ControllerBase
{
    [HttpPost("parse-order-v1")]
    public async Task<IActionResult> ParseOrderV1(
        [FromBody] ParseOrderRequest request,
        CancellationToken cancellationToken)
    {
        ParsedOrderEnvelopeDto result = await pipeline.ParseAsync(request.OrderText, null, cancellationToken);
        if (!result.Success)
        {
            return BadRequest(new { error = result.Error, details = new { } });
        }

        return Ok(result);
    }
}