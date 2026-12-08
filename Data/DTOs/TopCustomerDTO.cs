namespace WWI.WebAPI.Data.DTOs
{
    // Holds one customer's result for the top five customers report.
    public class TopCustomerDTO
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        // Total sales before tax for the selected month.
        public decimal TotalSales { get; set; }
    }
}