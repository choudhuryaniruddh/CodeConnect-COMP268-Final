using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    /// <summary>
    /// Calculates customer sales totals for the monthly report.
    /// </summary>
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            ILogger<InvoiceService> logger)
        {
            _invoiceRepository = invoiceRepository;
            _logger = logger;
        }

        public async Task<List<TopCustomerDTO>> GetTopCustomersAsync(
            int salespersonId, int year, int month)
        {
            var invoices = await _invoiceRepository
                .GetInvoicesForMonthAsync(salespersonId, year, month);

            var topCustomers = invoices
                // Combine invoices belonging to the same customer.
                .GroupBy(invoice => new
                {
                    invoice.CustomerId,
                    invoice.Customer.CustomerName
                })
                .Select(group => new TopCustomerDTO
                {
                    CustomerId = group.Key.CustomerId,
                    CustomerName = group.Key.CustomerName,

                    // Quantity times unit price gives sales before tax.
                    // A missing unit price contributes zero to the total.
                    TotalSales = group.Sum(invoice =>
                        invoice.InvoiceLines.Sum(line =>
                            line.Quantity * (line.UnitPrice ?? 0m)))
                })
                .OrderByDescending(customer => customer.TotalSales)
                // Use customer ID to keep tied results in a consistent order.
                .ThenBy(customer => customer.CustomerId)
                .Take(5)
                .ToList();

            return topCustomers;
        }
    }
}