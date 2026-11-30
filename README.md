# ContactManager

The project is based on .NET 10 and Angular 17.
Data is stored on SQL Server.

## Demo account

An admin user is seeded automatically on first run in the Development environment, but only
when the credentials are provided. Nothing sensitive is stored in this repository — configure
them with user-secrets or environment variables:

```powershell
dotnet user-secrets set "Admin:Email" "admin@example.com" --project ContactManager.Server
dotnet user-secrets set "Admin:Password" "ChangeMe!123" --project ContactManager.Server
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>" --project ContactManager.Server
```

If `Admin:Email` or `Admin:Password` is missing, seeding is skipped and a warning is logged.

## Getting started

1. Clone the repository.
2. Install the required frameworks (.NET 10 SDK, Node.js).
3. Configure `ConnectionStrings` in `appsettings.json` (or via user-secrets / environment variables).
4. Run the project.

> On first launch the Angular app may start before the server is ready, so the data may not load
> immediately. Refresh the page in the browser if that happens.

## Tests

```powershell
# Server: authorization/ownership integration tests
dotnet test ContactManager.sln

# Client: service, guard and component tests (Karma/Jasmine, headless Chrome)
cd contactmanager.client
npm run test:ci
```

The server suite uses `WebApplicationFactory` and SQLite in-memory, so it does not need SQL Server. It covers registration, the authenticated contact directory, owner-or-admin updates/deletes, admin overrides, and 404 `ProblemDetails`. The client suite covers `ContactService` HTTP behaviour and error handling, the auth guard, form validation and submission in each component.

`.github/workflows/ci.yml` runs both suites (plus the Angular production build) on every push and pull request.
