# ContactManager

[![CI](https://github.com/Aleks-g3/ContactManager/actions/workflows/ci.yml/badge.svg)](https://github.com/Aleks-g3/ContactManager/actions/workflows/ci.yml)

Full-stack contact manager: an **ASP.NET Core 11** minimal API with Identity /
Bearer authentication, plus an **Angular 17** client. Data is stored in SQL Server;
the integration tests use SQLite in-memory.

## Requirements

- .NET 11 SDK
- Node.js 20+
- SQL Server or LocalDB

## Getting started

1. Clone the repository.
2. Install the client dependencies:

   ```powershell
   cd contactmanager.client
   npm install
   cd ..
   ```

3. Configure the connection string and the seeded admin account with
   user-secrets or environment variables:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>" --project ContactManager.Server
   dotnet user-secrets set "Admin:Email" "admin@example.com" --project ContactManager.Server
   dotnet user-secrets set "Admin:Password" "ChangeMe!123" --project ContactManager.Server
   ```

4. Run the server:

   ```powershell
   dotnet run --project ContactManager.Server
   ```

   The SPA proxy starts the Angular client. Open the URL from
   `ContactManager.Server/Properties/launchSettings.json` (the client is served
   from `https://localhost:4200`). If the client starts before the API is ready,
   refresh the page.

## Demo account

The admin user is seeded on first run in Development, but only when both
`Admin:Email` and `Admin:Password` are configured. Nothing sensitive is stored
in this repository; seeding is skipped with a warning when either value is
missing.

## Tests

```powershell
# Server: 9 authorization/ownership integration tests (WebApplicationFactory + SQLite)
dotnet test ContactManager.sln

# Client: 24 service, guard and component tests (Karma/Jasmine, headless Chrome)
cd contactmanager.client
npm run test:ci
```

The server suite covers registration, the authenticated contact directory,
owner-or-admin updates/deletes, admin overrides, and 404 `ProblemDetails`. The
client suite covers `ContactService` HTTP behaviour and error handling, the auth
guard, form validation and submission in each component.

## CI

`.github/workflows/ci.yml` runs both suites and the Angular production build on
every push and pull request.
