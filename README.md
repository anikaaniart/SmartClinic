# SmartClinic

A clinic management Web API built with ASP.NET Core and a three-tier architecture.

## Projects

- `SmartClinic` — Web API
- `SmartClinic.BLL` — business logic
- `SmartClinic.DAL` — data access

## Run

Requirements: .NET 10 SDK and SQL Server LocalDB.

From the repository root:

```powershell
dotnet restore
dotnet build
dotnet run --project SmartClinic/SmartClinic.csproj