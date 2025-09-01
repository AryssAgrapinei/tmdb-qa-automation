# TMDB QA Automation (Selenium + RestSharp, .NET 8)

Covers:
- Task 1: UI filters (release date asc, multiple genres, range 1990–2005; bonus: calendar, user score)
- Task 2: validation of sort and filters (checked against API)
- Task 3: same filters via /discover/movie, compare UI vs API
- POM, NUnit, screenshots, simple config

## Prerequisites
- .NET SDK 8
- Google Chrome
- TMDB API key

## Config
Set environment variables:
- TMDB_API_KEY = YOUR_KEY
- HEADLESS = true (default) or false

### Linux/Mac
export TMDB_API_KEY=XXX
export HEADLESS=true

### Windows (PowerShell)
$env:TMDB_API_KEY="XXX"
$env:HEADLESS="true"

## Run
dotnet test -c Release

- Screenshots: `Tmdb.Tests/TestResults/Screenshots/`.
- If the UI DOM changes, API tests should still work: `ApiFiltersTests`.

## Notes
Important API params on /discover/movie: sort_by=primary_release_date.asc, with_genres, primary_release_date.gte/lte, vote_average.gte.
