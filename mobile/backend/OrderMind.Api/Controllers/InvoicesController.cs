using Microsoft.AspNetCore.Mvc;
using OrderMind.Infrastructure.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/invoices")]
public sealed class InvoicesController(SimpleInvoiceService invoiceService) : ControllerBase
{
    [HttpGet("{orderId:int}")]
    public IActionResult GetInvoice(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest(new { error = "Order ID must be greater than zero." });
        }

        InvoiceDto invoice = invoiceService.BuildSampleInvoice(orderId);
        return Ok(invoice);
    }

    [HttpGet("{orderId:int}/report")]
    public IActionResult DownloadInvoiceReport(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest(new { error = "Order ID must be greater than zero." });
        }

        InvoiceDto invoice = invoiceService.BuildSampleInvoice(orderId);
        byte[] bytes = invoiceService.GenerateSimpleInvoiceReportBytes(invoice);
        return File(bytes, "text/plain; charset=utf-8", $"{invoice.InvoiceNumber}.txt");
    }
}