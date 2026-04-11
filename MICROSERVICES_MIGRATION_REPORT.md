# WellTrack — Monolith to Microservices Migration Report

**Author:** shubhachand1  
**Date:** April 2026  
**Stack:** .NET 10 · ASP.NET Core · EF Core 10 · SQL Server · Ocelot 24.1 · JWT · MailKit

---

## Table of Contents

1. [What Was the Monolith?](#1-what-was-the-monolith)
2. [Why Microservices?](#2-why-microservices)
3. [Architecture Overview](#3-architecture-overview)
4. [Key Concepts Explained](#4-key-concepts-explained)
   - Ocelot API Gateway
   - HttpClient / IHttpClientFactory
   - JWT Token Forwarding
   - Shared Kernel
5. [Service-by-Service Extraction — Steps & Code](#5-service-by-service-extraction)
6. [Inter-Service Communication](#6-inter-service-communication)
7. [Full Request Flow (End to End)](#7-full-request-flow-end-to-end)
8. [Folder Structure](#8-folder-structure)
9. [Team Onboarding — From Clone to Running](#9-team-onboarding)
10. [API Quick Reference](#10-api-quick-reference)
11. [Common Pitfalls & Fixes](#11-common-pitfalls--fixes)

---

## 1. What Was the Monolith?

The original WellTrack was a **single ASP.NET Core application** inside `src/` containing all business modules in one process:

```
src/
  WellTrack.SharedKernel/        ← shared base classes, interfaces
  Modules/
    Identity/                    ← users, auth, roles
    Wellness/                    ← programs, activities, sessions
    Participation/               ← goals, enrollment, recommendations
    Engagement/                  ← engagement scores, feedback
    Compliance/                  ← audits, policies, compliance records
    Reporting/                   ← cross-module reports
    Notification/                ← email notifications
```

**Problems with the monolith:**
- All 7 modules shared one database and one process
- A crash in Reporting would take down Identity
- You couldn't scale Engagement independently from Compliance
- Every developer had to run everything to work on anything
- One deploy = touching every module at once

---

## 2. Why Microservices?

| Concern | Monolith | Microservices |
|---|---|---|
| Deployment | All-or-nothing | Deploy one service independently |
| Scaling | Scale everything | Scale only the busy service |
| Fault isolation | One crash = whole system down | Other services keep running |
| Team ownership | Everyone touches everything | Each team owns one service |
| Database | Shared DB = tight coupling | Each service owns its own DB |

---

## 3. Architecture Overview

```
                        ┌─────────────────────────────┐
                        │     CLIENT (Frontend/Postman) │
                        └──────────────┬──────────────┘
                                       │ HTTP
                                       ▼
                        ┌─────────────────────────────┐
                        │     API GATEWAY  :5000        │
                        │     (Ocelot 24.1)             │
                        │   • JWT validation            │
                        │   • Route forwarding          │
                        │   • Single entry point        │
                        └──┬──────┬──────┬──────┬──────┘
                           │      │      │      │
              ┌────────────┘  ┌───┘  ┌───┘  ┌──┘
              ▼               ▼      ▼      ▼
        ┌──────────┐  ┌──────────┐ ┌──────────┐ ┌──────────┐
        │ Identity │  │ Wellness │ │Participat│ │Engagement│
        │  :5001   │  │  :5002   │ │  :5003   │ │  :5004   │
        │  DB:     │  │  DB:     │ │  DB:     │ │  DB:     │
        │WellTrack_│  │WellTrack_│ │WellTrack_│ │WellTrack_│
        │ Identity │  │ Wellness │ │Participat│ │Engagemen │
        └──────────┘  └──────────┘ └────┬─────┘ └──────────┘
                                        │ HTTP POST
                                        ▼
        ┌──────────┐  ┌──────────┐ ┌──────────┐
        │Compliance│  │Reporting │ │Notificati│
        │  :5005   │  │  :5006   │ │  :5007   │
        │  DB:     │  │  DB:     │ │  DB:     │
        │WellTrack_│  │WellTrack_│ │WellTrack_│
        │Compliance│  │Reporting │ │Notificati│
        └──────────┘  └──────────┘ └──────────┘
```

**Traffic flow:**
- Frontend talks ONLY to `localhost:5000` (the Gateway)
- Gateway validates JWT, then proxies the request to the correct service
- Services talk to each other directly (HTTP) when needed — e.g., Reporting fetches data from Wellness, Participation, Engagement, Compliance, Identity
- Each service has its own SQL Server database

---

## 4. Key Concepts Explained

### 4.1 Ocelot API Gateway

**What is it?**  
Ocelot is a .NET library that turns an ASP.NET Core app into an API Gateway. Instead of the frontend knowing 8 different ports, it only knows one: port 5000. Ocelot reads `ocelot.json` and knows where to forward each route.

**How it works — ocelot.json example:**
```json
{
  "Routes": [
    {
      "UpstreamPathTemplate": "/api/v1/programs",
      "UpstreamHttpMethod": [ "GET", "POST" ],
      "DownstreamPathTemplate": "/api/v1/programs",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        { "Host": "localhost", "Port": 5002 }
      ],
      "AuthenticationOptions": {
        "AuthenticationProviderKey": "Bearer"
      }
    }
  ],
  "GlobalConfiguration": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

- `UpstreamPathTemplate` = what the client sends to `:5000`
- `DownstreamHostAndPorts` = where Ocelot forwards it (the actual service)
- `AuthenticationOptions` = Ocelot validates JWT before forwarding (no token = 401 immediately)

**Only one route has NO AuthenticationOptions** — the login endpoint:
```json
{
  "UpstreamPathTemplate": "/api/v1/auth/login",
  "UpstreamHttpMethod": [ "POST" ],
  "DownstreamPathTemplate": "/api/v1/auth/login",
  "DownstreamScheme": "http",
  "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 5001 }]
  // No AuthenticationOptions = public
}
```

**Gateway Program.cs — minimal setup:**
```csharp
builder.Configuration
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// JWT validation at gateway level
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", opts => {
        opts.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
        };
    });

builder.Services.AddOcelot(builder.Configuration);

app.UseAuthentication();
await app.UseOcelot();  // ← this intercepts ALL requests and proxies them
```

---

### 4.2 HttpClient / IHttpClientFactory

**What is it?**  
When one service (e.g., Reporting) needs data from another (e.g., Wellness), it makes an HTTP GET call. `IHttpClientFactory` is the .NET-recommended way to create these HTTP clients — it handles connection pooling and avoids socket exhaustion.

**Registration in Program.cs (Reporting service):**
```csharp
var urls = builder.Configuration.GetSection("ServiceUrls");

builder.Services.AddHttpClient("WellnessClient",
    c => c.BaseAddress = new Uri(urls["Wellness"]!));       // http://localhost:5002

builder.Services.AddHttpClient("ParticipationClient",
    c => c.BaseAddress = new Uri(urls["Participation"]!));  // http://localhost:5003

builder.Services.AddHttpClient("EngagementClient",
    c => c.BaseAddress = new Uri(urls["Engagement"]!));     // http://localhost:5004

builder.Services.AddHttpClient("ComplianceClient",
    c => c.BaseAddress = new Uri(urls["Compliance"]!));     // http://localhost:5005

builder.Services.AddHttpClient("IdentityClient",
    c => c.BaseAddress = new Uri(urls["Identity"]!));       // http://localhost:5001
```

**appsettings.json (Reporting service):**
```json
"ServiceUrls": {
  "Identity":      "http://localhost:5001",
  "Wellness":      "http://localhost:5002",
  "Participation": "http://localhost:5003",
  "Engagement":    "http://localhost:5004",
  "Compliance":    "http://localhost:5005"
}
```

**Usage in ReportingService.cs:**
```csharp
private HttpClient Client(string name)
{
    var client = _factory.CreateClient(name);
    // Forward the caller's JWT so downstream services can authenticate
    var auth = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
    if (!string.IsNullOrWhiteSpace(auth))
        client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
    return client;
}

private async Task<List<T>> GetList<T>(string clientName, string path)
{
    try {
        var result = await Client(clientName)
            .GetFromJsonAsync<ServiceResult<List<T>>>(path, JsonOpts);
        return result?.Data ?? new();
    }
    catch (Exception ex) {
        _logger.LogWarning(ex, "Downstream call failed — {Client} {Path}", clientName, path);
        return new();   // graceful degradation — report still returns partial data
    }
}
```

**Parallel calls (for performance):**
```csharp
// Get programs AND participation data at the same time instead of sequentially
var (programs, participations) = await FetchParallel(
    GetList<DProgramDto>("WellnessClient", "/api/v1/programs"),
    GetList<DParticipationDto>("ParticipationClient", "/api/v1/participation")
);

private static async Task<(T1, T2)> FetchParallel<T1, T2>(Task<T1> t1, Task<T2> t2)
{
    await Task.WhenAll(t1, t2);
    return (await t1, await t2);
}
```

---

### 4.3 JWT Token Forwarding

**The problem:**  
When a user (e.g., an HR manager) calls Reporting via the Gateway, their JWT token arrives at the Reporting service. When Reporting then calls Wellness to get program data, it needs to pass the token along — otherwise Wellness will return 401 (Unauthorized).

**The solution:**  
Each service that calls other services injects `IHttpContextAccessor` to read the incoming request's Authorization header and re-attaches it to every outgoing HttpClient call.

```csharp
var auth = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
// auth = "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

if (!string.IsNullOrWhiteSpace(auth))
    client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
```

**Flow:**
```
User → Gateway (validates JWT) → Reporting (reads JWT from request)
                                      → calls Wellness with same JWT
                                      → calls Participation with same JWT
                                      → calls Compliance with same JWT
```

---

### 4.4 Shared Kernel

**What is it?**  
`src/WellTrack.SharedKernel` is a class library referenced by ALL 8 services. It contains base classes, interfaces, and common response wrappers so you don't repeat them in every service.

**Contents:**
```
SharedKernel/
  Domain/
    BaseEntity.cs          ← Id (Guid), CreatedAt, UpdatedAt
    AuditableEntity.cs     ← + CreatedBy, UpdatedBy
    Enums/
      StatusType.cs        ← Active=1, Inactive=2, Pending=3, Completed=4...
      UserRole.cs          ← Admin, HR, Employee
  Application/
    Interfaces/
      ICurrentUserService  ← UserId, Email, Role from JWT claims
      IRepository<T>       ← generic CRUD
    Responses/
      ApiResponse<T>       ← { Succeeded, Message, Data, Errors }
      PagedResult<T>       ← { Items, TotalCount, Page, PageSize }
  Exceptions/
    NotFoundException, ValidationException, UnauthorizedException
  Packages: AutoMapper 16.1.1, BCrypt.Net, EF Core 10.0.4, Swashbuckle
```

**Advice:** Keep SharedKernel thin — only things truly used by all services. If a DTO or interface is used by only 2 services, don't put it in SharedKernel.

---

## 5. Service-by-Service Extraction

Each service was extracted using the same pattern. Here is the step-by-step process used for every service.

### Step 1 — Create the .NET Project

```bash
dotnet new webapi -n WellTrack.Services.Wellness -o WellTrack.Services.Wellness
```

Edit the `.csproj`:
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\src\WellTrack.SharedKernel\WellTrack.SharedKernel.csproj" />
  </ItemGroup>
</Project>
```

### Step 2 — Copy Module Code

Copy the module folders from the monolith into the new project, preserving structure:
```
WellTrack.Services.Wellness/
  Controllers/          ← from Modules/Wellness/Controllers/
  Application/
    Services/           ← IProgramService, ProgramService, ISessionService...
    DTOs/               ← ProgramDto, CreateProgramDto...
  Domain/
    Entities/           ← Program.cs, Activity.cs, Session.cs
  Infrastructure/
    EF/                 ← ProgramDbContext.cs
    Repositories/       ← ProgramRepository.cs
  Migrations/           ← EF migrations
  Extensions/           ← WellnessExtensions.cs (DI registration)
  Middleware/           ← ExceptionHandlingMiddleware.cs
  Program.cs
  appsettings.json
```

### Step 3 — Configure the Database

Each service gets its **own connection string pointing to its own database**:

**appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=WellTrack_Wellness;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "WellTrack",
    "Audience": "WellTrackUsers"
  }
}
```

**Database name per service:**
| Service | Database |
|---|---|
| Identity | WellTrack_Identity |
| Wellness | WellTrack_Wellness |
| Participation | WellTrack_Participation |
| Engagement | WellTrack_Engagement |
| Compliance | WellTrack_Compliance |
| Reporting | WellTrack_Reporting |
| Notification | WellTrack_Notification |

### Step 4 — Fix the DbContext MigrationsAssembly

In the monolith, all migrations lived in one project. Now each service owns its migrations, so you must tell EF where to find them:

```csharp
// Program.cs of each service
builder.Services.AddDbContext<ProgramDbContext>(opts =>
    opts.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsAssembly("WellTrack.Services.Wellness")  // ← this service's assembly
    ));
```

### Step 5 — Create the Migrations

```bash
cd WellTrack.Services.Wellness
dotnet ef migrations add InitialCreate
```

The migration runs automatically on startup (development only):
```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ProgramDbContext>();
    db.Database.Migrate();  // creates DB + tables if they don't exist
}
```

### Step 6 — Configure Ports

**launchSettings.json** (in Properties/):
```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "applicationUrl": "http://localhost:5002"
    }
  }
}
```

**Port assignments:**
| Service | Port |
|---|---|
| Gateway | 5000 |
| Identity | 5001 |
| Wellness | 5002 |
| Participation | 5003 |
| Engagement | 5004 |
| Compliance | 5005 |
| Reporting | 5006 |
| Notification | 5007 |

### Step 7 — Add JWT Auth

Every service (except Gateway) validates JWTs the same way:

**Extensions/JwtExtensions.cs:**
```csharp
public static IServiceCollection AddJwtAuthentication(
    this IServiceCollection services, IConfiguration config)
{
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opts => {
            opts.TokenValidationParameters = new TokenValidationParameters {
                ValidateIssuer           = true,
                ValidateAudience         = true,
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer              = config["Jwt:Issuer"],
                ValidAudience            = config["Jwt:Audience"],
                IssuerSigningKey         = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
            };
        });
    return services;
}
```

### Step 8 — Add to ocelot.json

Add routes for the new service in the Gateway's `ocelot.json`:

```json
{
  "UpstreamPathTemplate": "/api/v1/programs",
  "UpstreamHttpMethod": [ "GET", "POST" ],
  "DownstreamPathTemplate": "/api/v1/programs",
  "DownstreamScheme": "http",
  "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 5002 }],
  "AuthenticationOptions": { "AuthenticationProviderKey": "Bearer" }
},
{
  "UpstreamPathTemplate": "/api/v1/programs/{everything}",
  "UpstreamHttpMethod": [ "GET", "PUT", "DELETE" ],
  "DownstreamPathTemplate": "/api/v1/programs/{everything}",
  "DownstreamScheme": "http",
  "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 5002 }],
  "AuthenticationOptions": { "AuthenticationProviderKey": "Bearer" }
}
```

---

## 6. Inter-Service Communication

Two services needed to call each other. Here is how each dependency was broken.

### 6.1 Reporting → All Services

**Problem:** ReportingService needed data from 5 other services to build reports.

**Solution:** Named HttpClients + local mirror DTOs (no shared project reference).

```
WellTrack.Services.Reporting/
  Infrastructure/
    HttpClients/
      DownstreamDtos.cs   ← local mirror DTOs (DProgramDto, DEngagementDto, etc.)
```

Why local DTOs instead of sharing? If you add `<ProjectReference>` to Wellness from Reporting, they become coupled at compile time. A change in Wellness breaks Reporting's build. With local DTOs you only break at runtime if the JSON shape changes — much easier to manage.

```csharp
// DownstreamDtos.cs — mirrors the shape of other services' ApiResponse<T>
public class ServiceResult<T>
{
    public bool Succeeded { get; set; }
    public T? Data { get; set; }
}
public class DProgramDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Status { get; set; }   // StatusType stored as int
}
```

### 6.2 Participation → Notification

**Problem:** When a user joins an activity, Participation needs to send a notification. In the monolith it called `INotificationService` directly (same process). After extraction they're in separate services.

**Solution:** Created `NotificationHttpService` implementing the same `INotificationService` interface. Swapped the DI registration — controllers didn't change.

```csharp
// Before (monolith stub)
builder.Services.AddScoped<INotificationService, StubNotificationService>();

// After (real HTTP call)
builder.Services.AddHttpClient("NotificationClient",
    c => c.BaseAddress = new Uri(config["ServiceUrls:Notification"]!));
builder.Services.AddScoped<INotificationService, NotificationHttpService>();
```

The `NotificationHttpService` lives in the **same namespace** as the old stub, so all controllers compile without any change.

**Graceful degradation pattern** — if Notification service is down, Participation still works:
```csharp
public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto dto)
{
    try {
        var response = await Client().PostAsJsonAsync("/api/v1/notifications", dto);
        return await ReadResult<NotificationDto>(response) ?? FallbackDto(dto, "Pending");
    }
    catch (Exception ex) {
        _logger.LogWarning(ex, "Notification service unreachable");
        return FallbackDto(dto, "Failed");  // activity join still succeeds
    }
}
```

### 6.3 Notification → Identity (email lookup)

**Problem:** Notification service needed a user's email address to send email. In the monolith it called `IUserService`. After extraction, Identity owns users.

**Solution:** Created `IIdentityUserService` (local interface) + `IdentityHttpUserService` (HTTP call to Identity).

```csharp
// Infrastructure/Identity/IIdentityUserService.cs
public interface IIdentityUserService
{
    Task<string?> GetUserEmailAsync(Guid userId);
}

// Infrastructure/Identity/IdentityHttpUserService.cs
public class IdentityHttpUserService : IIdentityUserService
{
    public async Task<string?> GetUserEmailAsync(Guid userId)
    {
        var response = await _client.GetFromJsonAsync<ApiResponse<UserDto>>(
            $"/api/v1/users/{userId}");
        return response?.Data?.Email;
    }
}
```

---

## 7. Full Request Flow (End to End)

### Example: HR Manager generates a Program Report

```
Step 1: HR logs in
  POST http://localhost:5000/api/v1/auth/login
  Body: { "email": "hr@welltrack.com", "password": "..." }
  → Gateway forwards to Identity (5001) — no auth required
  ← Identity returns JWT token

Step 2: HR requests report
  GET http://localhost:5000/api/v1/reports/programs
  Header: Authorization: Bearer <JWT>

Step 3: Gateway
  - Reads the route from ocelot.json: /api/v1/reports/* → port 5006
  - Validates the JWT (checks signature, expiry, issuer)
  - If valid: proxies request to Reporting (5006)
  - If invalid: returns 401 immediately

Step 4: Reporting service (5006)
  - ReportsController → ReportingService.GetProgramReportAsync()
  - Fires TWO parallel HTTP calls:
      → GET http://localhost:5002/api/v1/programs  (Wellness)
      → GET http://localhost:5003/api/v1/participation  (Participation)
  - Both calls include the same Authorization: Bearer <JWT>
  - Wellness and Participation each validate the JWT themselves
  - Results come back as JSON

Step 5: Reporting assembles the report
  - Joins program data with participation counts
  - Returns: { Succeeded: true, Data: { Programs: [...], TotalEnrollments: 42 } }

Step 6: Gateway returns the response to HR
  - HR's browser/Postman sees the combined report
```

---

## 8. Folder Structure

```
Cts_Wellness_Project/
│
├── run-all.ps1                         ← starts all 8 services in separate windows
├── WellTrack.slnx                      ← Visual Studio solution file
├── Directory.Build.targets             ← SDK bug workaround (ocelot.json phantom item)
│
├── src/
│   └── WellTrack.SharedKernel/         ← shared base classes (referenced by all services)
│       ├── Domain/
│       │   ├── BaseEntity.cs
│       │   ├── AuditableEntity.cs
│       │   └── Enums/ (StatusType, UserRole)
│       ├── Application/
│       │   ├── Interfaces/ (ICurrentUserService, IRepository<T>)
│       │   └── Responses/ (ApiResponse<T>, PagedResult<T>)
│       └── Exceptions/
│
├── WellTrack.Gateway/                  ← :5000 — API Gateway (Ocelot)
│   ├── Program.cs
│   ├── ocelot.json                     ← 63 route definitions
│   └── appsettings.json
│
├── WellTrack.Services.Identity/        ← :5001 — users, auth, JWT issuance
├── WellTrack.Services.Wellness/        ← :5002 — programs, activities, sessions
├── WellTrack.Services.Participation/   ← :5003 — goals, enrollment, recommendations
│   └── Infrastructure/Notification/
│       └── NotificationHttpService.cs  ← calls Notification service via HTTP
├── WellTrack.Services.Engagement/      ← :5004 — engagement scores, feedback
├── WellTrack.Services.Compliance/      ← :5005 — audits, policies, records
├── WellTrack.Services.Reporting/       ← :5006 — aggregated reports (calls 5 services)
│   └── Infrastructure/HttpClients/
│       └── DownstreamDtos.cs           ← local mirror DTOs (no cross-project reference)
├── WellTrack.Services.Notification/    ← :5007 — email notifications (MailKit)
│
└── tests/
    ├── WellTrack.Wellness.Tests/
    ├── WellTrack.Participation.Tests/
    ├── WellTrack.Engagement.Tests/
    ├── WellTrack.Compliance.Tests/
    ├── WellTrack.Identity.Tests/
    ├── WellTrack.Reporting.Tests/
    ├── WellTrack.Notification.Tests/
    └── WellTrack.Integration.Tests/
```

---

## 9. Team Onboarding

These are the exact steps a new team member needs to go from zero to all services running.

### Prerequisites

Install these if not already present:
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express (or full SQL Server)
- Visual Studio 2022 v17.12+ **or** VS Code with C# extension
- Git

### Step 1 — Clone the Repository

```bash
git clone <repo-url>
cd Cts_Wellness_Project
```

### Step 2 — Create the Databases in SQL Server

Open **SQL Server Management Studio (SSMS)** and run:

```sql
CREATE DATABASE WellTrack_Identity;
CREATE DATABASE WellTrack_Wellness;
CREATE DATABASE WellTrack_Participation;
CREATE DATABASE WellTrack_Engagement;
CREATE DATABASE WellTrack_Compliance;
CREATE DATABASE WellTrack_Reporting;
CREATE DATABASE WellTrack_Notification;
```

Or use the script at `src/scripts/CreateLocalDatabases.sql` if it exists.

### Step 3 — Verify Connection Strings

Each service has its own `appsettings.json`. Check that the connection string matches your SQL Server instance. The default uses `.\SQLEXPRESS`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=WellTrack_Wellness;Trusted_Connection=True;TrustServerCertificate=True"
}
```

If you use a named instance or full SQL Server, update `Server=.\\SQLEXPRESS` to:
- Full SQL Server (default): `Server=localhost`
- Named instance: `Server=.\YOURINSTANCENAME`

**You must update this in all 7 service appsettings.json files.**

### Step 4 — Run Migrations (Tables are auto-created)

You do **not** need to run `dotnet ef database update` manually. Every service runs its own EF migrations on startup when in Development mode:

```csharp
// This runs automatically in each service's Program.cs
if (app.Environment.IsDevelopment())
{
    db.Database.Migrate();  // creates tables if they don't exist
}
```

Just start the services (Step 5) and the tables will be created automatically.

### Step 5 — Build the Solution

Open Visual Studio → **Build → Rebuild Solution** (`Ctrl+Shift+B`)

Or from command line:
```bash
dotnet build WellTrack.slnx
```

### Step 6 — Start All Services

**Option A — PowerShell script (recommended):**
```powershell
# From the project root
.\run-all.ps1
```
This opens 8 separate PowerShell windows, one per service.

**Option B — Visual Studio:**  
Set multiple startup projects: right-click solution → Properties → Multiple startup projects → set all 8 to "Start".

**Option C — Individual terminals:**
```bash
# Terminal 1
cd WellTrack.Gateway && dotnet run

# Terminal 2
cd WellTrack.Services.Identity && dotnet run

# Terminal 3
cd WellTrack.Services.Wellness && dotnet run

# ... repeat for all services
```

### Step 7 — Get a JWT Token (Login)

```http
POST http://localhost:5000/api/v1/auth/login
Content-Type: application/json

{
  "email": "admin@welltrack.com",
  "password": "Admin@123"
}
```

Copy the token from the response. Use it in all subsequent requests:
```
Authorization: Bearer <your-token-here>
```

### Step 8 — Verify Services are Running

Each service has Swagger at its direct port:
```
http://localhost:5001/swagger   ← Identity
http://localhost:5002/swagger   ← Wellness
http://localhost:5003/swagger   ← Participation
http://localhost:5004/swagger   ← Engagement
http://localhost:5005/swagger   ← Compliance
http://localhost:5006/swagger   ← Reporting
http://localhost:5007/swagger   ← Notification
```

All production traffic goes through the Gateway at `http://localhost:5000`.

---

## 10. API Quick Reference

All calls go to `http://localhost:5000`. Add `Authorization: Bearer <token>` header to all except login.

### Identity (5001)
| Method | Route | Description |
|---|---|---|
| POST | `/api/v1/auth/login` | Login — returns JWT |
| POST | `/api/v1/auth/logout` | Logout |
| GET | `/api/v1/users` | List all users (Admin) |
| GET | `/api/v1/users/{id}` | Get user by ID |
| GET | `/api/v1/employees` | List employees |

### Wellness (5002)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/programs` | List programs |
| POST | `/api/v1/programs` | Create program |
| GET | `/api/v1/programs/{id}` | Get program |
| PUT | `/api/v1/programs/{id}` | Update program |
| DELETE | `/api/v1/programs/{id}` | Delete program |
| GET | `/api/v1/activities` | List activities |
| POST | `/api/v1/activities` | Create activity |

### Participation (5003)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/participation` | My participation records |
| POST | `/api/v1/participation` | Enroll in program |
| GET | `/api/v1/goals` | My goals |
| POST | `/api/v1/goals` | Create goal |
| GET | `/api/v1/recommendations` | Get recommendations |

### Engagement (5004)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/engagement` | Engagement records |
| POST | `/api/v1/engagement` | Log engagement |
| GET | `/api/v1/feedback` | Feedback list |
| POST | `/api/v1/feedback` | Submit feedback |

### Compliance (5005)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/audits` | List audits |
| POST | `/api/v1/audits` | Create audit |
| GET | `/api/v1/compliance-records` | Compliance records |
| GET | `/api/v1/policies` | List policies |

### Reporting (5006)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/reports/programs` | Program report (calls Wellness + Participation) |
| GET | `/api/v1/reports/engagement` | Engagement report (calls Engagement) |
| GET | `/api/v1/reports/compliance` | Compliance report (calls Compliance) |
| GET | `/api/v1/reports/participation-trends` | Trends (calls Participation + Wellness) |
| GET | `/api/v1/reports/engagement-scores` | Score breakdown (calls Engagement) |
| GET | `/api/v1/reports/user-distribution` | User stats (calls Identity) |

### Notification (5007)
| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/notifications` | My notifications |
| POST | `/api/v1/notifications` | Create notification |
| PATCH | `/api/v1/notifications/{id}/read` | Mark as read |
| DELETE | `/api/v1/notifications/{id}` | Delete notification |

---

## 11. Common Pitfalls & Fixes

### "Port already in use" on startup
Another process is using the port.
```powershell
netstat -ano | findstr :5002       # find the PID
taskkill /PID <pid> /F             # kill it
```

### 401 Unauthorized from Gateway
- Token expired → log in again
- Wrong `Jwt:Key` in one of the services — all services and the Gateway must use the **same** key in appsettings.json

### 502 Bad Gateway / service not reachable
- The downstream service (e.g., Wellness) is not running
- Check that all 8 PowerShell windows from `run-all.ps1` are open and running

### MSB3021 / MSB3027 — DLL file locked
Happens when you try to rebuild in Visual Studio while services are running.
**Fix:** Close all service windows → Rebuild Solution → restart services.
**Permanent fix:** Visual Studio → Tools → Options → Projects and Solutions → Build and Run → "On Run, when projects are out of date" → **Never Build**

### EF Migration errors on startup
```
"There is already an object named 'X' in the database"
```
The database already has tables from a previous run with different migrations.
```bash
# Drop and recreate the database
DROP DATABASE WellTrack_Wellness;
CREATE DATABASE WellTrack_Wellness;
# Restart the service — it will re-run Migrate() and recreate tables
```

### "Cannot find ocelot.json"
The file must be in `WellTrack.Gateway/` root. Rebuild the Gateway project.

### Reporting returns empty data
All downstream services must be running. Reporting gracefully returns empty lists if a service is unreachable, but will log a warning. Check the Reporting console window for `LogWarning` messages.

---

*Report generated: April 2026 — WellTrack Microservices Migration*
