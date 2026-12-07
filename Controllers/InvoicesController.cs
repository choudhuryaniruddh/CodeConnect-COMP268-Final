using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<InvoicesController> _logger;

        public InvoicesController(
            IInvoiceService invoiceService,
            ILogger<InvoicesController> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        [HttpGet("top-customers")]
        public async Task<ActionResult<List<TopCustomerDTO>>> GetTopCustomers(
            [FromQuery] int salespersonId,
            [FromQuery] int year,
            [FromQuery] int month)
        {
            // Check inputs before requesting data from the service.
            if (salespersonId <= 0)
            {
                return BadRequest("Salesperson ID must be greater than zero.");
            }

            // The repository needs to calculate the start of the next month.
            if (year < 1 || year > 9998)
            {
                return BadRequest("Year must be between 1 and 9998.");
            }

            if (month < 1 || month > 12)
            {
                return BadRequest("Month must be between 1 and 12.");
            }

            var customers = await _invoiceService
                .GetTopCustomersAsync(salespersonId, year, month);

            // An empty list is valid when there are no matching sales.
            return Ok(customers);
        }
    }
}