# Vehicle Recall API Testing

[![tests](https://github.com/renteria-luis/nhtsa-recall-tests/actions/workflows/tests.yml/badge.svg)](https://github.com/renteria-luis/nhtsa-recall-tests/actions/workflows/tests.yml)

API tests in C# and NUnit for the public vehicle recall API of NHTSA, the US road safety agency.

## What is tested and why

Car owners use this data to check if a vehicle needs a safety repair. The tests cover valid searches, searches with no results and invalid input.

| Endpoint | Returns |
|---|---|
| `GET /recalls/recallsByVehicle` | Recalls for a make, model and model year |
| `GET /recalls/campaignNumber` | One recall by campaign number |
| `GET /products/vehicle/modelYears` | List of model years |

## How to run it

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download) and run

```bash
dotnet test RecallApiTests
```

To run only the smoke tests

```bash
dotnet test RecallApiTests --filter TestCategory=Smoke
```

GitHub Actions runs the full suite on every push ([tests.yml](.github/workflows/tests.yml)).

## Test design

[docs/test-cases.md](docs/test-cases.md) has 14 cases, each linked to a user story. 8 are automated and run as 14 tests, because some use several inputs. Model years are tested with boundary values. Makes, models and campaign numbers are tested with equivalence classes.

Recall data changes, so no test checks an exact number of recalls. The tests check that `Count` equals the number of results and that every result matches the search.

TC-06 and TC-07 cover a known defect. They assert the current response and will fail when the API is fixed.

## Latest results

| Date | Passed | Failed | Skipped |
|---|---|---|---|
| 2026-12-24 | 14 | 0 | 0 |

[All runs](https://github.com/renteria-luis/nhtsa-recall-tests/actions). The tests call the live API and also fail when it is down.

## Defects found

- [#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1) `recallsByVehicle` returns 400 for a valid vehicle with no recalls

## What's next

- Postman collection in GitHub Actions
- Small search page tested with Selenium WebDriver

Data from [NHTSA](https://www.nhtsa.gov/nhtsa-datasets-and-apis).
