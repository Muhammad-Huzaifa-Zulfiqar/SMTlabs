# SMT Lab 9 - Product Management System (ASP.NET Core MVC)

ASP.NET Core 8 MVC + EF Core (SQLite) + Repository pattern.

## Features
- Full CRUD for **Products** and **Categories** (Controller -> View, strongly typed models)
- Product <-> Category one-to-many relationship (category dropdown, delete protection)
- Search by name, filter by category, sorting, paging (5 per page), total stock value
- Server-side + client-side validation (data annotations, jQuery validation)
- Anti-forgery tokens, `[Bind]` against over-posting, TempData success/error messages
- Low-stock / out-of-stock badges, empty states
- Seed data: 4 categories, 9 products

## Run
```bash
cd ProductManagement.Web
dotnet restore
dotnet run
```
Open http://localhost:5090 (database `products.db` is created and seeded on first run).

## EF Core migration (optional but recommended for the lab)
```bash
dotnet tool install --global dotnet-ef
cd ProductManagement.Web
# delete products.db first if it already exists
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Structure
```
Controllers/   ProductsController, CategoriesController
Models/        Product, Category, ViewModels/ProductListViewModel
Data/          AppDbContext, DbSeeder
Repositories/  IProductRepository, ProductRepository, ICategoryRepository, CategoryRepository
Views/         Products/*, Categories/*, Shared/_Layout
```

## Screenshots to take
Product list, search/filter result, create (validation error), create (success), edit, details,
delete confirmation, categories list, trying to delete a category with products (error message), empty state.
