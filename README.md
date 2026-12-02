# Delvinsmart Web API

ASP.NET Core 8 Web API with JWT authentication.

## Requirements

- .NET 8 SDK
- Access to the configured application database and external services when running integration endpoints

Check the installed SDK:

```powershell
dotnet --info
```

## Run locally

The Debug build defaults to the `Development` environment when no environment is explicitly configured. In Development, the API generates a secure process-local JWT signing key when one is not supplied.

```powershell
dotnet restore .\DelvinsmartWebAPI.csproj
dotnet build .\DelvinsmartWebAPI.csproj --configuration Debug
dotnet run --project .\DelvinsmartWebAPI.csproj --configuration Debug
```

The local Visual Studio profile is also available in `Properties\launchSettings.json`.

> Restart the application after changing JWT configuration. Development JWTs are process-local and become invalid after an application restart.

## JWT configuration

### Development

A development-only signing key is generated automatically when no key is configured. An explicit local key can also be supplied through User Secrets:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "replace-with-a-random-secret-at-least-32-characters" --project .\DelvinsmartWebAPI.csproj
dotnet user-secrets set "Jwt:AccessTokenMinutes" "15" --project .\DelvinsmartWebAPI.csproj
```

### Staging and production

Staging and production must provide a secret of at least 32 characters. Do not commit the signing key to this repository.

PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:Jwt__SigningKey = "replace-with-a-secret-from-the-deployment-secret-store"
dotnet run --project .\DelvinsmartWebAPI.csproj --configuration Release
```

The configuration key `Jwt:SigningKey` maps to the environment variable `Jwt__SigningKey` because double underscores represent configuration sections in ASP.NET Core.

## Test and verification

Build the project:

```powershell
dotnet build .\DelvinsmartWebAPI.csproj --configuration Debug --no-restore
```

Run all discovered tests:

```powershell
dotnet test --configuration Debug --no-restore
```

If the repository contains no test project, `dotnet test` may report that no tests were discovered. At minimum, verify that the API starts successfully and that the authentication endpoints can issue and validate a token.

## Git verification

Review the working tree before committing:

```powershell
git status --short
git diff --check
git diff -- README.md DelvinsmartWebAPI\Program.cs DelvinsmartWebAPI.Authentication\JwtOptions.cs Properties\launchSettings.json
```

Confirm that no secrets are staged:

```powershell
git diff --cached --check
git grep -n -i -E "Jwt__SigningKey|Jwt:SigningKey|password|connectionstring" -- ':!README.md'
```

Commit only after reviewing the diff:

```powershell
git add README.md DelvinsmartWebAPI\Program.cs DelvinsmartWebAPI.Authentication\JwtOptions.cs Properties\launchSettings.json
git diff --cached --check
git commit -m "Document local JWT setup and verification"
```

Never commit production JWT signing keys, passwords, connection strings, or User Secrets files.
