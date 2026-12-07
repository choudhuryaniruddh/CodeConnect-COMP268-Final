using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        // Gets invoices needed for one salesperson's monthly report.
        Task<List<Invoice>> GetInvoicesForMonthAsync(
            int salespersonId, int year, int month);
    }
}