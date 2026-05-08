# FAST Societies Management System

C# Windows Forms desktop application for managing student societies, memberships, events, tickets, announcements, tasks, and admin reporting.

## Build and Run

```powershell
dotnet build FastSocietiesManagement.sln
dotnet run --project src\FastSocieties.WinForms\FastSocieties.WinForms.csproj
```

The app runs immediately with seeded local JSON data for live demo. New accounts and changes persist after closing the app.

Default local data file:

```text
%LOCALAPPDATA%\FastSocietiesManagementSystem\data.json
```

For a custom demo data file, set `FAST_SMS_DATA_FILE` before running the app.

## Demo Accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@fast.edu.pk | admin123 |
| Society Head | head@fast.edu.pk | head123 |
| Student | student@fast.edu.pk | student123 |

## SQL Server Setup

Run the schema and seed scripts against SQL Server:

```powershell
sqlcmd -S .\SQLEXPRESS -E -i database\schema.sql
sqlcmd -S .\SQLEXPRESS -E -i database\seed.sql
```

Then set a connection string before running the app:

```powershell
$env:FAST_SMS_CONNECTION = "Server=.\SQLEXPRESS;Database=FastSocietiesDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project src\FastSocieties.WinForms\FastSocieties.WinForms.csproj
```

## Submission Artifacts

| Artifact | Path |
|---|---|
| How to run on another PC | `HOW_TO_RUN_ON_ANOTHER_PC.md` |
| Application source | `src/FastSocieties.WinForms` |
| SQL schema | `database/schema.sql` |
| SQL seed data | `database/seed.sql` |
| ERD source | `database/erd.mmd` |
| Report source | `docs/analysis-report.md` |
| DOCX report | `docs/FAST-Societies-Management-System-Report.docx` |
| Metrics script | `tools/calculate-metrics.ps1` |
| Automated tests and fault injection | `tests/FastSocieties.Tests` |

## Automated Tests and Fault Injection

```powershell
dotnet test FastSocietiesManagement.sln
```

The MSTest project includes 14 automated service test cases and 6 automated fault-injection scenarios. Fault injection covers user-store read failure, registration write failure, duplicate registration state, over-capacity event state, inactive actor state, and orphaned registration data.

## Metrics Script

```powershell
.\tools\calculate-metrics.ps1
```

The script reports production application LOC for COCOMO and a separate application-plus-tests LOC count for the expanded submission evidence.
