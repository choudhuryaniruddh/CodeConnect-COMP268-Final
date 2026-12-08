# Testing Record

## Manual Report Checks

| Check | Expected result | Observed result |
|---|---|---|
| Salesperson 7, January 2016 | Up to five customers, highest sales first | Five customers returned |
| Month 13 in Swagger | HTTP 400 | HTTP 400 returned |
| Salesperson 7, June 2016 | Empty result | API returned an empty list |
| Empty result on frontend | Show an explanation | No customer sales found message displayed |
| Salesperson ID 0 | Reject invalid input | Validation message displayed |
| Year 10000 | Reject invalid input | Validation message displayed |
| API stopped | Show a request error | Error message displayed |

## January 2016 Results

Salesperson ID: 7

| Customer ID | Sales before tax |
|---|---:|
| 26 | 22,523.00 |
| 535 | 13,667.60 |
| 519 | 12,898.80 |
| 510 | 12,056.80 |
| 87 | 10,456.40 |

The frontend displayed the same results as Swagger.
This checks consistency between the API response and the page.
It is not an independent verification of the database calculation.

## Build Checks

- API Release build passed with four existing starter-code warnings.
- Angular production build passed.
- C# formatting check completed without reporting issues.
- The updated GitHub Actions workflow passed.

## Testing Scope

The report was tested manually using Swagger and the browser.
GitHub Actions checks builds.