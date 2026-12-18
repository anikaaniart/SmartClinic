# SmartClinic — Group Initial Setup Handoff

এই document-এ group leader এখন পর্যন্ত নতুন SmartClinic repository-তে কী foundation তৈরি করেছে এবং group members clone করার আগে কী বাকি আছে, তা লেখা হলো। বন্ধুর পুরোনো project এই repository-তে copy/upload করা হয়নি; এই project নতুন করে তৈরি হচ্ছে।

## 1. Repository ও project structure

GitHub repository clone করা হয়েছে:

`D:\Study Materials\10th Semester\10th Advanced Programming With Dot Net [A]\Assignment\SmartClinic`

বর্তমান project layout:

```text
SmartClinic/                         # Git repository root
├── SmartClinic/                     # ASP.NET Core Web API project
│   ├── Program.cs
│   ├── appsettings.json
│   └── SmartClinic.csproj
├── SmartClinic.BLL/                 # Business Logic Layer class library
│   └── SmartClinic.BLL.csproj
├── SmartClinic.DAL/                 # Data Access Layer class library
│   └── SmartClinic.DAL.csproj
├── README.md                        # GitHub repository তৈরির সময় এসেছে
└── .gitignore
```

API project-এর actual project/assembly name `SmartClinic`; এটি Web API layer। BLL ও DAL আলাদা class library project।

## 2. Architecture ও references

Project reference flow ঠিক করা হয়েছে:

```text
SmartClinic (API) → SmartClinic.BLL → SmartClinic.DAL
```

API থেকে DAL-এ direct project reference রাখা হয়নি। Controller API layer-এ থাকবে; business rules/service BLL-এ; entity, DbContext, repository ও EF migration DAL-এ থাকবে।

## 3. Packages যোগ করা হয়েছে

- `SmartClinic.DAL`: `Microsoft.EntityFrameworkCore.SqlServer` 10.0.16, `Microsoft.EntityFrameworkCore.Design` 10.0.16, `Microsoft.EntityFrameworkCore.Tools` 10.0.16
- `SmartClinic.BLL`: `AutoMapper` 17.0.0
- `SmartClinic` API: `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16
- API project-এ transitive vulnerability fix করতে `Microsoft.Bcl.Cryptography` 10.0.16 যোগ করা হয়েছে।

## 4. Database/DI foundation

- DAL-এ `Data/ClinicDbContext.cs` তৈরি হয়েছে। আপাতত DbContext খালি, কারণ entity models এখনো যোগ হয়নি।
- DAL-এর `DependencyInjection.cs`-এ SQL Server DbContext registration যোগ হয়েছে।
- BLL-এর `DependencyInjection.cs` DAL ও AutoMapper registration যোগ করে।
- API `Program.cs` থেকে configured connection string নিয়ে BLL registration call করা হয়েছে।
- Local connection string name `Default`; SQL Server LocalDB database name `SmartClinicDb`.
- Empty DbContext-এ migration তৈরি করা হয়নি. Entity/schema changes যোগ হলে members নিজেদের feature branch-এ assigned model-গুলোর migration তৈরি করবে; branches merge হওয়ার পর database update করবে.

## 5. API smoke check

`Program.cs`-এ health endpoint আছে:

`GET /api/health`

API চালালে console-এ দেখানো localhost base URL-এর শেষে `/api/health` দিয়ে Postman-এ request পাঠালে `200 OK` আসছে। Postman হবে group-এর প্রধান API test tool। Swagger UI এখনো configure করা হয়নি; `/swagger`-এ 404 আসা expected.

## 6. Build

Package restore/build সফল হয়েছে। Microsoft.Bcl.Cryptography-এর vulnerable 10.0.2 transitive version override করে 10.0.16 নেওয়ার পর শেষ build সফল হয়েছে এবং warning দেখায়নি.

## 7. Temporary/template files

Visual Studio template থেকে আসা WeatherForecast controller/model এখনো আছে। আপাতত রেখে দেওয়া হয়েছে; পরে group চাইলে delete করবে.

## 8. GitHub push status — group members clone করার আগে leader-কে করতে হবে

GitHub push authentication error দিয়েছে: “Invalid username or token. Password authentication is not supported”. Local project files/commit থাকলেও successful push নিশ্চিত হয়নি। Leader Visual Studio-তে GitHub account sign-in করে **Git → Push** করবে। Push সফল না হওয়া পর্যন্ত members-দের clone করে কাজ শুরু করতে বলা যাবে না.

README.md GitHub থেকে clone করার সময় ছিল। README update করা হয়েছে কি না leader যাচাই করে run/setup instructions ঠিক রাখবে.

## 9. Group feature ownership (agreed plan)

- Member 1 / Leader: User, Patient; auth/JWT, registration/login, patient profile, final integration.
- Member 2: Department, Doctor.
- Member 3: Schedule, Appointment.
- Member 4: Prescription, Invoice.

প্রত্যেকে আলাদা PC ও local database-এ কাজ করবে। `main` integrated branch; member-রা assigned feature branch-এ ছোট, focused commit নিয়মিত push করবে। Program.cs/DI, ClinicDbContext, shared AutoMapper profile, config, migration snapshot ও Postman collection পরিবর্তনের আগে group-এর সঙ্গে coordinate করবে.

## 10. এখনো করা হয়নি

- Domain entities, DTO, repositories, services, controllers/endpoints.
- JWT setup, password hashing, roles/authorization rules.
- AutoMapper profiles.
- Domain model migrations; database update.
- Complete Postman collection; authentication/booking/billing workflow.
- README final setup instructions verification.
- GitHub-এ সফল push; member access ও clone.

## Clone-ready হওয়ার আগে leader-এর checklist

1. README run/setup instructions review/update.
2. `git status` check, files stage, baseline commit complete.
3. GitHub account authentication fix করে `main` push successful করা.
4. Group members-কে repository access দিয়ে clone, restore, build করতে বলা.
