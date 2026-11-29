# Three EF Core ASP.NET Core Web API Projects

This repository contains three independent .NET 8 Web API projects:
- ECommerceApi
- LibraryApi
- HealthcareApi

Each project uses SQL Server, EF Core, DTOs, manual mapping, asynchronous controller actions, Swagger, and Fluent API relationship configuration.

## Requirements
- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Run any project
Open a terminal in the desired project folder, then:
```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Change the connection string in `appsettings.json` first. Each project has its own database name.

## Important design notes
- Join entities use composite primary keys: `(OrderId, ProductId)`, `(BookId, BorrowerId)`, and `(PatientId, DoctorId)`.
- E-commerce deletes: Order -> OrderDetail cascades; Product/Category and Customer/Order use Restrict to prevent accidental deletion of referenced records.
- Library deletes: Author -> Book is Restrict; deleting a Book or Borrower cascades its Loan rows.
- Healthcare deletes: deleting a Patient or Doctor cascades related Appointment rows.
- Controllers accept and return DTOs only. Entity classes are internal to the persistence layer.
- The sample DTOs intentionally keep the assignment's listed fields. Add validation attributes and business rules before production deployment.

## API endpoints
For every entity:
- `GET /api/{controller}`
- `GET /api/{controller}/{id}` (join entities use their composite keys in route)
- `POST /api/{controller}`
- `PUT /api/{controller}/{id}` (join entities use composite keys)
- `DELETE /api/{controller}/{id}` (join entities use composite keys)

## DB diagram instructions
See `Database-Diagram-Instructions.md`.
