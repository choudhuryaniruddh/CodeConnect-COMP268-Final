# CodeConnect | WWI Customer Sales Report

## About the Project
This is our COMP268 Enterprise Application Development 2 final project.

The API starter was provided by the Business Information Systems faculty at Saskatchewan Polytechnic. It uses Microsoft's Wide World Importers sample database.

We reused our existing Angular frontend and added a monthly top five customers report.

## Team
- Aniruddh Choudhury
- Vineesh

## Implemented User Story
A salesperson can view their top five customers for a selected month and year, ranked by sales before tax.

The user enters a salesperson ID, year and month. The report displays:
- Customer ID
- Customer name
- Total sales before tax

Sales are calculated using quantity multiplied by unit price. Credit notes are excluded. Results are sorted from highest to lowest sales, with customer ID used to break ties.

## Features
- Monthly top five customers report
- Input validation
- Loading and error messages
- Empty-result message when no sales are found
- API documentation and testing through Swagger
- GitHub Actions checks for API builds, C# formatting and frontend builds

The salesperson ID is a report filter. The application does not include a login system.

## Project Structure
- Controllers: receive requests and return HTTP responses
- Services: calculate and rank customer sales
- Repositories: retrieve invoice data from the database
- Data/DTOs: define the report data returned to the frontend
- Models: represent database entities
- frontend: contains the Angular application

## Requirements
- .NET 9 SDK
- Visual Studio with ASP.NET development support
- SQL Server with the WideWorldImporters database restored
- Node.js 22 and npm

## Database Setup
Restore the Wide World Importers sample database in SQL Server.

Database download:
https://github.com/Microsoft/sql-server-samples/releases/tag/wide-world-importers-v1.0

Update WWIConString in appsettings.json to match your SQL Server instance:

```json
"ConnectionStrings": {
  "WWIConString": "Server=localhost;Database=WideWorldImporters;Trusted_Connection=True;TrustServerCertificate=True"
}
```

This connection uses Windows authentication.

## Running the API
1. Clone the team repository.
2. Open WWI.WebAPI.sln in Visual Studio.
3. Check the database connection string.
4. Run the project using the HTTPS profile.
5. Open https://localhost:7108/swagger.
6. Open https://localhost:7108/dbtest to check database connectivity.

If your API uses a different port, update the URL in:
frontend/src/app/services/invoice-service.ts

## Running the Frontend
Keep the API running.

Open a terminal in the frontend folder and run:

```bash
npm ci
npm start
```

Open:
http://localhost:4200/top-customers

The API allows frontend requests from http://localhost:4200.

## Example Report
Use these values:
- Salesperson ID: 7
- Year: 2016
- Month: January

These values returned five customers in our local database.

API request:

```text
GET /api/Invoices/top-customers?salespersonId=7&year=2016&month=1
```

## Checks Completed
- January 2016 for salesperson 7 returned five customers.
- Month 13 returned HTTP 400 in Swagger.
- June 2016 returned an empty list.
- The frontend displayed validation and empty-result messages.
- Stopping the API caused the frontend to display an error message.
- The API Release build passed with four existing starter-code warnings.
- The Angular production build passed.
- The C# formatting check passed.
- The updated GitHub Actions workflow passed.

The report checks were performed manually. The workflow checks builds and formatting; it does not test the live database report.

## Git Workflow
The report was developed on feature/top-customers with separate commits for the DTO, repository, service, endpoint and frontend changes.

Branch naming:
- main: merged project
- feature/<name>: feature work
- docs/<name>: documentation updates

## GitHub Actions
The workflow is stored in .github/workflows/main.yml.

It runs on:
- Pushes to main and feature branches
- Pull requests targeting main
- Manual runs

The API job restores dependencies, builds the API, checks formatting and prepares downloadable API output.

The frontend job installs dependencies, builds Angular and saves the frontend output.

These outputs are downloadable build artifacts. The workflow does not deploy the website.