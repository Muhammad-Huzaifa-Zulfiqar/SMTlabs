# FormForge - Lab 8: Razor Pages CRUD with the Repository Pattern

Form-management slice of FormForge (UC-03, UC-04; FR-10, FR-11, FR-12) in ASP.NET Core 8 Razor Pages,
EF Core + SQLite.

## Run
```bash
cd FormForge.Web
dotnet restore
dotnet run
```
Open http://localhost:5080 . On first start the database `formforge.db` is created and 3 sample forms are seeded.

## Create a real EF Core migration (lab requirement)
```bash
dotnet tool install --global dotnet-ef
cd FormForge.Web
dotnet ef migrations add InitialCreate
dotnet ef database update
```
The seeder calls `Migrate()` automatically once a migration exists (otherwise `EnsureCreated()`).
If you already ran the app once, delete `formforge.db` before adding the migration.

## Layers
Razor Page -> IFormRepository -> FormRepository -> AppDbContext -> SQLite
Pages depend only on `IFormRepository`, never on `DbContext`.

## Screenshots to take
1. List page with data   2. Create with validation error   3. Successful create
4. Edit   5. Details   6. Delete confirmation   7. Empty state (delete all forms, or search for a non-existent name)
