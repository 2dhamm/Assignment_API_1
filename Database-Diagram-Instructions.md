# Generate an EF Core / SQL Server Database Diagram

## 1. Create the database from EF Core
For each project, run these commands in its folder:
```bash
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
```
Use the project's configured SQL Server connection string. If using SQL Server Express, replace LocalDB with your SQL Server instance name.

## 2. View the diagram in SQL Server Management Studio (SSMS)
1. Open SSMS and connect to the same SQL Server instance used by the connection string.
2. Expand **Databases** and select the generated database (`ECommerceDb`, `LibraryDb`, or `HealthcareDb`).
3. Expand **Database Diagrams**.
4. If prompted, install diagram support objects by accepting the prompt (requires suitable database permissions).
5. Right-click **Database Diagrams** -> **New Database Diagram**.
6. Select all application tables (and optionally `__EFMigrationsHistory`) -> **Add** -> **Close**.
7. Arrange the tables so relationship lines are readable. Save the diagram with a descriptive name.
8. Take a screenshot for submission. Repeat for all three databases if the instructor expects a diagram per project.

## 3. Visual Studio alternative
1. Open **View -> SQL Server Object Explorer**.
2. Connect to the SQL Server instance and expand **Databases**.
3. Expand the target database and inspect **Tables** and **Keys**. Visual Studio's SQL Server Object Explorer may not expose the classic SSMS diagram designer in every edition/version.
4. If the diagram designer is unavailable, use SSMS as described above.

## 4. Verify relationships
- E-commerce: Categories -> Products; Customers -> Orders; Orders -> OrderDetails <- Products.
- Library: Authors -> Books; Books -> Loans <- Borrowers.
- Healthcare: Patients -> Appointments <- Doctors.

The EF Core migrations create the actual SQL foreign keys. The diagram is generated from those database constraints, not from screenshots of the C# classes.
