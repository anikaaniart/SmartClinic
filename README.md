# SmartClinic

A clinic management Web API built with ASP.NET Core and a three-tier architecture.

## Architecture

- `SmartClinic` — ASP.NET Core Web API
- `SmartClinic.BLL` — DTOs, AutoMapper mappings, and business services
- `SmartClinic.DAL` — EF Core entities, repositories, database context, and migrations

Request flow: API Controller -> BLL Service -> DAL Repository -> SQL Server.

## Requirements

- .NET 10 SDK
- SQL Server instance
- EF Core command-line tools 10.x for migrations

The solution file is `SmartClinic/SmartClinic.slnx`. Commands below are run from the repository root.

## Local configuration

The tracked connection string in `SmartClinic/appsettings.json` uses the default SQL Server instance (`Server=.`). Change `ConnectionStrings:Default` to match your local SQL Server instance if needed.

JWT signing key and Admin credentials are read from .NET User Secrets. They are not committed to the repository. The API seeds an Admin account on startup when `Admin:Email` and `Admin:Password` are configured and that email does not already exist.

Set local values from the repository root. Replace the placeholder values with your own:

```powershell
dotnet user-secrets set "Jwt:Key" "<your-long-random-key>" --project .\SmartClinic\SmartClinic.csproj
dotnet user-secrets set "Admin:Email" "admin@smartclinic.local" --project .\SmartClinic\SmartClinic.csproj
dotnet user-secrets set "Admin:Password" "<your-local-admin-password>" --project .\SmartClinic\SmartClinic.csproj
```

Do not commit real passwords, JWT keys, or bearer tokens.

## Restore, migrate, build, and run

Run these commands from the repository root:

```powershell
dotnet restore .\SmartClinic\SmartClinic.slnx
dotnet ef database update --project .\SmartClinic.DAL\SmartClinic.DAL.csproj --startup-project .\SmartClinic\SmartClinic.csproj
dotnet build .\SmartClinic\SmartClinic.slnx
dotnet run --project .\SmartClinic\SmartClinic.csproj
```

The HTTPS launch profile currently uses `https://localhost:7160`; use the URL printed by the API if it differs.

Health check:

```text
GET https://localhost:7160/api/health
```

## API features

Protected endpoints require a JWT bearer token. Roles are `Admin`, `Doctor`, and `Patient`.

| Feature | Endpoints | Access |
| --- | --- | --- |
| Authentication | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| Patient profile | `GET /api/patients/me`, `PUT /api/patients/me` | Patient |
| Departments | `GET /api/departments`, `GET /api/departments/{id}` | Public |
| Department management | `POST /api/departments`, `PUT /api/departments/{id}`, `DELETE /api/departments/{id}` | Admin |
| Doctors | `GET /api/doctors`, `GET /api/doctors/{id}` | Public |
| Doctor management | `POST /api/doctors`, `PUT /api/doctors/{id}`, `DELETE /api/doctors/{id}` | Admin |
| Appointments | `POST /api/appointments`, `GET /api/appointments/my`, `DELETE /api/appointments/{id}` | Patient |
| Medical records | `POST /api/medical-records`, `GET /api/medical-records/doctor` | Doctor |
| Patient medical records | `GET /api/medical-records/my` | Patient |
| Prescriptions | `POST /api/prescriptions`, `GET /api/prescriptions/doctor` | Doctor |
| Patient prescriptions | `GET /api/prescriptions/my` | Patient |

An Admin manages departments and doctor accounts. Patients can book and cancel their own appointments. The assigned Doctor can add a medical record after the appointment time has passed; this marks the appointment completed. The Doctor can then create a structured prescription for that medical record.

## Postman testing

See `SMARTCLINIC_POSTMAN_TESTING_GUIDE.txt` for the numbered local testing steps and sample request bodies.


