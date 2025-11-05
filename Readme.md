# How to Run HolidayApi

## Prerequisites
- .NET 8 or .NET 9 SDK installed

## Build the Solution

Open a terminal in the workspace root directory:

```
dotnet build
```

## Run the API Project

```
dotnet run --project HolidayApi/HolidayApi.csproj
```

The API will start and listen on the configured port (see `appsettings.json` or console output).

## Run Tests

```
dotnet test
```

## API Usage

See controllers and endpoints in `HolidayApi/Controllers/HolidaysController.cs` for available routes and usage.
Use swagger to test the endpoints
