# Test cases

NHTSA Recalls API (`https://api.nhtsa.gov`) and the [lookup page](https://renteria-luis.github.io/nhtsa-recall-tests/), last run on 2026-12-24.

## User stories

- US-1. As a car owner, I want to look up recalls by make, model and year so that I know if my car needs a safety repair.
- US-2. As a car owner, I want a clear response when there are no recalls or my search is wrong so that I don't misread the result.
- US-3. As a service advisor, I want to look up a recall by campaign number so that I can explain what it covers.

## API cases

Automated cases have a test with the same ID in `RecallApiTests/`. The rest are run by hand with curl.

| ID | Story | Endpoint | Technique | Input | Expected result | Actual result | Tag | Automated |
|---|---|---|---|---|---|---|---|---|
| TC-01 | US-1 | recallsByVehicle | Functional | honda, civic, 2016 | 200, `Count` equals the number of results, every result is a 2016 Honda Civic | Pass | Smoke | Yes |
| TC-02 | US-1 | recallsByVehicle | Functional | honda, civic, 2016 | Every recall has campaign number, component, summary, consequence and remedy | Pass | Smoke | Yes |
| TC-03 | US-1 | recallsByVehicle | Equivalence class | HONDA CIVIC, honda civic and Honda Civic, 2016 | Same vehicle in upper, lower and mixed case | Pass | Regression | Yes |
| TC-04 | US-1 | recallsByVehicle | Boundary value | volkswagen, volkswagen, 1949 (first listed year) and 1948 | Recalls for 1949, none for 1948 | Pass | Regression | Yes |
| TC-05 | US-1 | modelYears | Boundary value | `issueType=r&max=200` | Last entry is the newest model year | Fail, last entry is 9999 | Regression | No |
| TC-06 | US-2 | recallsByVehicle | Equivalence class | Make `notamake`, model `notamodel`, year `abcd` | Error that names the invalid value | Fail ([#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1)), 400 with "Results returned successfully" | Regression | Yes |
| TC-07 | US-2 | recallsByVehicle | Functional | honda, cr-z, 2016 (valid vehicle, no recalls) | 200 with `Count` 0 | Fail ([#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1)), 400 with `Count` 0 | Regression | Yes |
| TC-08 | US-2 | recallsByVehicle | Equivalence class | honda, civic, no year | 400 with a message that names the missing parameter | Fail ([#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1)), 400 with "Results returned successfully" | Regression | No |
| TC-09 | US-2 | recallsByVehicle | Equivalence class | `modelyear` in lower case | 400 with a message that names the missing parameter | Fail ([#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1)), same response as TC-08 | Regression | No |
| TC-10 | US-3 | campaignNumber | Equivalence class | 16V526000 (exists) and 99V999999 (does not exist) | 200 for both, with only that campaign and with no results | Pass | Smoke | Yes |
| TC-11 | US-3 | campaignNumber | Equivalence class | No parameter | 400 with a message that names the missing parameter | Pass | Regression | No |
| TC-12 | US-1 | recallsByVehicle | Equivalence class | chrysler, 2016, `town and country` and `town & country` | Both find the vehicle, or an error says the model is unknown | Fail ([#1](https://github.com/renteria-luis/nhtsa-recall-tests/issues/1)), `town & country` returns 400 and no recalls | Regression | No |
| TC-13 | US-1 | recallsByVehicle | Non-functional | honda, civic, 2016 | Response in under 30 seconds | Pass, 0.4 seconds | Smoke | Yes |
| TC-14 | US-1 | modelYears | Functional | `issueType=r` without `max` | Full list, or a sign that it is cut | Fail, returns 20 of 81 entries and `count` is 20 | Regression | No |

TC-06 and TC-07 assert the current response, so the suite stays green until the API changes.

## Lookup page cases

All three are automated in `UiTests/`.

| ID | Story | Technique | Input | Expected result | Actual result | Tag |
|---|---|---|---|---|---|---|
| TC-15 | US-1 | Functional | 2016 Honda Civic | Shows the list of recalls and the total | Pass | Smoke |
| TC-16 | US-2 | Functional | 2016 Honda CR-Z (valid vehicle, no recalls) | Says no recalls were found and asks to check the spelling | Pass | Regression |
| TC-17 | US-2 | Boundary value | Year 1948, one below the minimum | The search is not sent | Pass | Regression |
