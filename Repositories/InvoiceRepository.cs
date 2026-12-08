using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    /// <summary>
    /// Provides database access for invoice headers and lines.
    /// </summary>
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<InvoiceRepository> _logger;

        public InvoiceRepository(
            WideWorldContext context,
            ILogger<InvoiceRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Invoice>> GetInvoicesForMonthAsync(
            int salespersonId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1);

            return await _context.Set<Invoice>()
                // This report only reads data.
                .AsNoTracking()
                // Load the customer name and lines used to calculate sales.
                .Include(invoice => invoice.Customer)
                .Include(invoice => invoice.InvoiceLines)
                .Where(invoice =>
                    invoice.SalespersonPersonId == salespersonId &&
                    invoice.InvoiceDate >= startDate &&
                    invoice.InvoiceDate < endDate &&
                    !invoice.IsCreditNote)
                .ToListAsync();
        }
    }
}