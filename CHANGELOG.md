# Final Project Change Notes

## Top Customers DTO
Where: Data/DTOs/TopCustomerDTO.cs

Added CustomerId, CustomerName and TotalSales.
This gives the frontend only the fields needed for the report.
The DTO carries data. It does not query the database or calculate sales.

## Invoice Repository
Where: Repositories/InvoiceRepository.cs
Contract: Repositories/Interfaces/IInvoiceRepository.cs

Added a method to retrieve invoices for one salesperson and month.
Included the customer and invoice lines needed for the calculation.
Excluded credit notes.
Used AsNoTracking because this report only reads data.

## Invoice Service
Where: Services/InvoiceService.cs
Contract: Services/Interfaces/IInvoiceService.cs

Grouped invoices by customer.
Calculated sales before tax using quantity multiplied by unit price.
Sorted sales from highest to lowest and selected up to five customers.
Used customer ID to give a consistent order when sales totals match.

This calculation belongs in the service because it is business logic.

## Invoice Controller
Where: Controllers/InvoicesController.cs

Added the GET top-customers endpoint.
Checked the salesperson ID, year and month.
Invalid input returns HTTP 400.
Valid input returns HTTP 200 with the report results.

## Application Setup
Where: Program.cs

Registered the invoice repository and service for dependency injection.
Changed the database setup to read WWIConString from configuration.
Added CORS so the Angular frontend on localhost:4200 can call the API.

## Angular Model and Service
Where:
- frontend/src/app/models/top-customer.ts
- frontend/src/app/services/invoice-service.ts

Added a TypeScript interface matching the report response.
Added an HTTP request that sends salesperson ID, year and month to the API.

## Report Page
Where: frontend/src/app/top-customers/

Added the filter form and report table.
Added input validation, loading, error and empty-result messages.
Added CSS for spacing, readable rows and smaller screens.

## Navigation
Where: frontend/src/app/

Added the Top Customers navigation link and route.
Updated the home page and project labels.
Redirected the old customers route to the report page.

