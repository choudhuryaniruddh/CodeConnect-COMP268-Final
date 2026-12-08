using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<TopCustomerDTO>> GetTopCustomersAsync(
            int salespersonId, int year, int month);
    }
}