# Vehicle Recall API Testing

[![tests](https://github.com/renteria-luis/nhtsa-recall-tests/actions/workflows/tests.yml/badge.svg)](https://github.com/renteria-luis/nhtsa-recall-tests/actions/workflows/tests.yml)

API tests in C# and NUnit for the public vehicle recall API of NHTSA, the US road safety agency.

The repo also has a [recall lookup page](https://renteria-luis.github.io/nhtsa-recall-tests/) that uses the same API and is tested with Selenium WebDriver.

[![Recall lookup page showing 6 recalls for a 2019 Chevrolet Bolt EV](docs/recall-lookup.png)](https://renteria-luis.github.io/nhtsa-recall-tests/)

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
dotnet test UiTests
```

`UiTests` needs Google Chrome.

To run only the API smoke tests

```bash
dotnet test RecallApiTests --filter TestCategory=Smoke
```

GitHub Actions runs both suites on every push ([tests.yml](.github/workflows/tests.yml)).

To open the page locally, run this and go to `http://localhost:8000`

```bash
python3 -m http.server --directory site
```

GitHub Actions publishes the page to GitHub Pages when `site/` changes ([pages.yml](.github/workflows/pages.yml)).

## Test design

[docs/test-cases.md](docs/test-cases.md) has 14 API cases and 3 page cases, each linked to a user story. 8 API cases are automated and run as 14 tests, because some use several inputs. Model years are tested with boundary values. Makes, models and campaign numbers are tested with equivalence classes.

Recall data changes, so no test checks an exact number of recalls. The tests check that `Count` equals the number of results and that every result matches the search.

TC-06 and TC-07 cover a known defect. They assert the current response and will fail when the API is fixed.

The page tests run in headless Chrome with a page object and explicit waits.

## Latest results

Run on 2026-12-24

| Suite | Passed | Failed | Skipped |
|---|---|---|---|
| RecallApiTests | 14 | 0 | 0 |
| UiTests | 3 | 0 | 0 |

[All runs](https://github.com/renteria-luis/nhtsa-recall-tests/actions). The tests call the live API and also fail when it is down.

## Defects found

- [#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1) `recallsByVehicle` returns 400 for a valid vehicle with no recalls

## What's next

- Postman collection in GitHub Actions

Data from [NHTSA](https://www.nhtsa.gov/nhtsa-datasets-and-apis).
