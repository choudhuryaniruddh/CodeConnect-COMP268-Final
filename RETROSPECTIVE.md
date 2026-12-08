# Project Retrospective

## Project Goal

Add a monthly top five customers report to the provided
Wide World Importers API and connect it to our Angular frontend.

The report allows a user to enter a salesperson ID, year and
month, then view up to five customers ranked by sales before tax.

## What Went Well

- Separating the controller, service and repository gave each
  part of the API a clear responsibility.
- Testing the endpoint in Swagger before connecting Angular
  helped check the API response separately.
- The frontend displayed the same report results as Swagger.
- Validation and error messages helped explain invalid inputs,
  empty results and connection problems.
- The API and Angular builds passed, and the completed
  GitHub Actions workflow passed.
- Separate feature commits made the changes easier to follow.

## What Did Not Go Well

- Work was not shared between both team members. Aniruddh
  completed the implementation and testing, which increased
  his workload.
- The pull request did not receive a teammate review.
- The starter GitHub Actions workflow contained step names
  without commands, so the initial workflow runs failed.
- The API project included Angular TypeScript compilation
  entries that needed to be removed so Angular could handle
  its own build.
- The report was tested manually. Automated report tests
  were not added.

## What I Learned

- The controller handles HTTP requests and input validation.
- The service handles business logic, including calculating
  and ranking customer sales.
- The repository retrieves the required database records.
- A DTO returns only the information needed by the frontend.
- Angular uses an HTTP service to request data from the API.
- A successful local build does not confirm that the
  GitHub Actions workflow is configured correctly.
- A clear commit message should describe changes that
  I can explain during the walkthrough.

## What I Would Improve Next Time

- Agree on individual tasks and deadlines at the beginning.
- Check progress regularly so unfinished work is identified early.
- Test the provided build workflow earlier in the project.
- Arrange a teammate review before merging the feature.
- Add automated tests for report calculations and validation.
- Check report totals independently against a database query.

## Current Outcome

The monthly top five customers report is implemented.
Manual checks, API and Angular builds, C# formatting checks,
and the updated GitHub Actions workflow passed.

Documentation and presentation preparation are the remaining
tasks before submission.