# FormForge – CRUD with Razor Pages (ASP.NET Core + MS SQL Server)

**Project:** FormForge – hosted form backend for static websites
**Topic:** CRUD (Create, Read, Update, Delete) using ASP.NET Core Razor Pages, Entity Framework Core and MS SQL Server

## 1. Folder structure
```
FormForge_CRUD_with_Razor_Pages_ASP_Core/
├── FormForge_CRUD_Razor.sln          ← open in Visual Studio 2022
├── Database/FormForgeRazorDb.sql     ← optional SQL script
└── FormForge.RazorCrud/
    ├── Program.cs                    ← Razor Pages + DbContext + seed data
    ├── appsettings.json              ← SQL Server connection string
    ├── Models/Form.cs, Submission.cs ← entities with validation attributes
    ├── Data/FormForgeContext.cs      ← EF Core DbContext (one-to-many, cascade delete)
    ├── Data/SeedData.cs              ← sample forms and submissions
    ├── Pages/Index                   ← dashboard (counts)
    ├── Pages/Forms/                  ← Index, Create, Edit, Details, Delete
    ├── Pages/Submissions/            ← Index, Create, Edit, Details, Delete
    └── Pages/Shared/_Layout.cshtml   ← Bootstrap 5 layout + navbar
```

## 2. Entities
| Form | Submission |
|---|---|
| Id (PK), Name*, Description, NotificationEmail, AllowedDomain, RecaptchaEnabled, IsActive, CreatedAt | Id (PK), FormId (FK)*, SenderName*, SenderEmail*, Message*, IsSpam, SubmittedAt |

Relationship: **one Form → many Submissions**. Deleting a form deletes its submissions (UC-03).

## 3. Run it
1. Edit the connection string in `appsettings.json` if needed:
   - Default: `Server=localhost;Database=FormForgeRazorDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
   - SQL Express: `Server=localhost\\SQLEXPRESS;...` · LocalDB: `Server=(localdb)\\mssqllocaldb;...`
2. Open `FormForge_CRUD_Razor.sln` → press **F5** (or `cd FormForge.RazorCrud` → `dotnet run`).
3. The database and tables are created automatically and filled with sample data.
   Open `https://localhost:7090`.

(Optional: EF migrations instead of EnsureCreated – remove the `EnsureCreated()` line, then run
`Add-Migration InitialCreate` and `Update-Database` in the Package Manager Console.)

## 4. CRUD operations
| Operation | Forms page | Submissions page | Requirement |
|---|---|---|---|
| **Create** | `/Forms/Create` | `/Submissions/Create` | FR-10, UC-03 / UC-01 |
| **Read (list)** | `/Forms` – search by name, filter active | `/Submissions` – filter by form, search, hide spam, newest first | FR-12, UC-05 |
| **Read (one)** | `/Forms/Details/{id}` (shows its submissions) | `/Submissions/Details/{id}` | UC-05 |
| **Update** | `/Forms/Edit/{id}` – rename + settings | `/Submissions/Edit/{id}` – e.g. mark spam | FR-10, FR-11, UC-04 |
| **Delete** | `/Forms/Delete/{id}` (cascade) | `/Submissions/Delete/{id}` | FR-10, UC-03 |

## 5. Validation (server + client side)
- Form name required (2–100 chars) – UC-03 "Empty name: rejected"
- Notification email must be valid; allowed domain must look like `example.com` – UC-04
- Submission needs a form, name, valid email and message; inactive forms reject new submissions
- Client-side validation uses jQuery Validation Unobtrusive (`_ValidationScriptsPartial`)

## 6. Test cases
| TC | Steps | Expected |
|---|---|---|
| 1 | Run app | Dashboard shows 2 forms, 4 submissions, 1 spam |
| 2 | Forms → Create, leave name empty | "Form name is required." |
| 3 | Create "Feedback Form" with email `abc` | "Enter a valid email address." |
| 4 | Create "Feedback Form" with valid data | Redirect to list, success message, new row |
| 5 | Search "contact" | Only Contact Form shown |
| 6 | Edit Feedback Form → rename, set domain `mysite.com` | List shows new values |
| 7 | Details of Contact Form | Shows settings + 3 submissions, spam row red |
| 8 | Submissions → Add, select Feedback Form | Saved, shown at top of list |
| 9 | Edit a submission → tick Spam | Badge changes to Spam |
| 10 | Submissions → Hide spam | Spam rows hidden |
| 11 | Edit a form → untick Active, then try Add Submission to it | "This form is not active." |
| 12 | Delete a submission | Removed from list |
| 13 | Delete Contact Form | Form and its submissions removed (check in SSMS) |

## 7. Check data in SSMS
```sql
USE FormForgeRazorDb;
SELECT * FROM Forms;
SELECT s.*, f.Name FROM Submissions s JOIN Forms f ON f.Id = s.FormId ORDER BY s.SubmittedAt DESC;
```
