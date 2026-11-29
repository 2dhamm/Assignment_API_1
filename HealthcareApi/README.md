# HealthcareApi

## Run
1. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
2. Install EF CLI if needed: `dotnet tool install --global dotnet-ef`
3. From this folder run:
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
   ```
4. Open the Swagger URL printed by `dotnet run`.

Composite primary keys:
- Appointment
