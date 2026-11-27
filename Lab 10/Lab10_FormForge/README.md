# Lab 10 – FormForge REST API (ASP.NET Core + MS SQL Server) and Swagger Testing

**Project:** FormForge – a hosted form backend for static websites
**Part A:** Build a REST API using ASP.NET Core and MS SQL Server
**Part B:** Test the REST API using Swagger (see `Lab10_PartB_Swagger_Testing.md`)

---

## 1. Folder contents

```
Lab10_FormForge/
├── FormForge.sln                      ← open this in Visual Studio 2022
├── README.md                          ← this file (Part A)
├── Lab10_PartB_Swagger_Testing.md     ← Part B test cases
├── Database/
│   └── FormForgeDb.sql                ← MS SQL script (tables, keys, indexes)
└── FormForge.Api/
    ├── FormForge.Api.csproj
    ├── Program.cs                     ← DI, EF Core, JWT, Swagger setup
    ├── appsettings.json               ← connection string, JWT key, limits
    ├── FormForge.Api.http             ← optional requests for VS / VS Code
    ├── Properties/launchSettings.json ← opens /swagger on start
    ├── Models/Entities.cs             ← AppUser, Form, Submission, Webhook, WebhookLog
    ├── Data/AppDbContext.cs           ← EF Core DbContext (relations, cascade delete)
    ├── Dtos/Dtos.cs                   ← request/response models + validation
    ├── Services/Services.cs           ← JWT, IP hashing, rate limiter, reCAPTCHA, email, webhooks
    ├── Swagger/SubmissionBodyOperationFilter.cs
    └── Controllers/
        ├── AuthController.cs          ← register / login
        ├── AccountController.cs       ← plan, quota, upgrade
        ├── FormsController.cs         ← CRUD + settings
        ├── PublicSubmitController.cs  ← POST /f/{id}  (visitor)
        ├── SubmissionsController.cs   ← list, get, delete, CSV export
        └── WebhooksController.cs      ← add, list, remove, delivery logs
```

## 2. Requirements

| Tool | Version |
|---|---|
| .NET SDK | 8.0 |
| Visual Studio 2022 (ASP.NET workload) **or** VS Code + C# Dev Kit | latest |
| SQL Server | 2019/2022 Express, Developer, or LocalDB |
| SSMS (optional) | to view tables |

## 3. Database setup (MS SQL Server)

1. Open `FormForge.Api/appsettings.json` and set the connection string for your SQL Server:

   | Your SQL Server | Connection string |
   |---|---|
   | Default instance | `Server=localhost;Database=FormForgeDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true` |
   | SQL Express | `Server=localhost\\SQLEXPRESS;Database=FormForgeDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true` |
   | LocalDB (comes with VS) | `Server=(localdb)\\mssqllocaldb;Database=FormForgeDb;Trusted_Connection=True;MultipleActiveResultSets=true` |
   | SQL login | `Server=localhost;Database=FormForgeDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True` |

2. Create the tables — **either**:
   - run `Database/FormForgeDb.sql` in SSMS, **or**
   - just run the API: it calls `EnsureCreated()` and builds the database automatically.

   (Optional, EF migrations instead: delete the `EnsureCreated()` block in Program.cs, then
   `dotnet ef migrations add InitialCreate` and `dotnet ef database update`.)

### Database design

```
Users (1) ──< Forms (1) ──< Submissions
                  │
                  └──< Webhooks (1) ──< WebhookLogs
```
Deleting a form cascades to its submissions, webhooks and webhook logs (UC-03).

## 4. Run the API

**Visual Studio:** open `FormForge.sln` → select the **https** profile → press **F5**.
**Command line:**
```bash
cd FormForge.Api
dotnet restore
dotnet run --launch-profile https
```
Swagger UI opens at **https://localhost:7080/swagger** (HTTP: http://localhost:5080/swagger).
If the browser warns about the certificate, run `dotnet dev-certs https --trust` once.

## 5. REST API endpoints

| # | Method | Endpoint | Auth | Purpose | Requirement |
|---|---|---|---|---|---|
| 1 | POST | `/api/auth/register` | – | Register owner, returns JWT | FR-9, UC-02 |
| 2 | POST | `/api/auth/login` | – | Sign in, returns JWT | FR-9, UC-02 |
| 3 | GET | `/api/account/me` | JWT | Plan, quota, usage this month | NFR-12 |
| 4 | POST | `/api/account/upgrade` | JWT | Free → Paid (1,000/month), simulated Stripe | FR-17, UC-09 |
| 5 | GET | `/api/forms` | JWT | List **own** forms only | FR-12 |
| 6 | GET | `/api/forms/{id}` | JWT | Get form + endpoint URL | FR-12 |
| 7 | POST | `/api/forms` | JWT | Create form | FR-10, UC-03 |
| 8 | PUT | `/api/forms/{id}` | JWT | Rename form | FR-10 |
| 9 | PUT | `/api/forms/{id}/settings` | JWT | Notification email, allowed domain, reCAPTCHA | FR-11, UC-04 |
| 10 | DELETE | `/api/forms/{id}` | JWT | Delete form (+ submissions, webhooks) | FR-10 |
| 11 | POST | `/f/{id}` | – | **Visitor submits form** (JSON or form-encoded) | FR-1 … FR-8, UC-01 |
| 12 | GET | `/api/forms/{formId}/submissions` | JWT | List, newest first, spam marked, paging | FR-12, UC-05 |
| 13 | GET | `/api/forms/{formId}/submissions/{id}` | JWT | One submission | UC-05 |
| 14 | DELETE | `/api/forms/{formId}/submissions/{id}` | JWT | Delete one submission | – |
| 15 | GET | `/api/forms/{formId}/submissions/export` | JWT | Download CSV | FR-13, UC-06 |
| 16 | GET | `/api/forms/{formId}/webhooks` | JWT | List webhooks | FR-14 |
| 17 | POST | `/api/forms/{formId}/webhooks` | JWT | Add webhook URL | FR-14, UC-07 |
| 18 | DELETE | `/api/forms/{formId}/webhooks/{webhookId}` | JWT | Remove webhook | FR-14 |
| 19 | GET | `/api/forms/{formId}/webhooks/logs` | JWT | Delivery status log | FR-15 |
| 20 | GET | `/health` | – | Health check for uptime monitor | NFR-3 |

### Status codes used
`200 OK`, `201 Created`, `204 No Content`, `302 Found` (redirect), `400 Bad Request`, `401 Unauthorized`,
`402 Payment Required` (quota), `403 Forbidden` (domain), `404 Not Found`, `409 Conflict`,
`413 Payload Too Large`, `429 Too Many Requests`, `500` (generic message only).

## 6. How the requirements are implemented

| Requirement | Where / how |
|---|---|
| FR-1 JSON + form-encoded | `PublicSubmitController.ReadFieldsAsync` reads both content types |
| FR-2 404 unknown form | first check in `Submit` |
| FR-3 honeypot | field `_gotcha` filled → stored with `IsSpam = true`, still returns 200 |
| FR-4 / NFR-9 rate limit | `SubmissionRateLimiter` – 5 per minute per hashed IP per form → 429 |
| FR-5 reCAPTCHA | `GoogleRecaptchaVerifier` (field `g-recaptcha-response`). `appsettings.json` uses Google's public **test** secret key, which accepts any token |
| FR-6 / NFR-12 quota | counts non-spam submissions this month → 402. Free = 50, Paid = 1,000 |
| FR-7 storage | `Submissions.DataJson` + `FormId` + `IsSpam` + `IpHash` |
| FR-8 redirect | `_redirect` only followed if it is http(s) **and** on the form's `AllowedDomain` |
| FR-9 auth | PBKDF2 password hash (`PasswordHasher`) + JWT bearer tokens |
| FR-10 / FR-11 | `FormsController` create, rename, delete, settings |
| FR-12 / NFR-6 ownership | every query filters by `OwnerId` from the JWT → another owner's form gives 404 |
| FR-13 CSV | `SubmissionsController.ExportCsv` – one column per field, header-only when empty |
| FR-14 / FR-15 webhooks | `WebhooksController` + `WebhookDispatcher` (5 s timeout, status logged) |
| FR-16 email | `LoggingEmailNotificationService` writes the email to the console log (Resend is out of scope for the lab) |
| NFR-10 privacy | only salted SHA-256 IP hash is stored |
| NFR-11 reliability | submission saved **before** email/webhooks; their failures are caught and logged |
| NFR-13 1 MB limit | `[RequestSizeLimit(1 MB)]` → 413 |

### Known issues from the requirements document – fixed in this API
1. **Open redirect:** `_redirect` must be on the form's allowed domain.
2. **JSON `null` or array → server error:** now returns **400**.
3. **Spam stored before rate limit:** rate limit now runs **first**.
4. **Raw database error text:** a global exception handler returns a generic 500 message.

### Adaptations for this lab
The original design uses Supabase (Postgres + Supabase Auth + row-level security), Resend and Stripe.
In this lab those are replaced by **MS SQL Server + EF Core**, **ASP.NET Core JWT auth**,
owner-filtered queries (in place of RLS), a logged email, and a simulated upgrade endpoint.
