# How to Run This Project on Another PC

Project: FAST Societies Management System  
Technology: C# Windows Forms, .NET 9, optional SQL Server database

## 1. What to Copy

Copy this ZIP file or the full project folder to the other PC:

```text
FastSocietiesManagement_Submission.zip
```

After extracting it, the folder should contain:

```text
FastSocietiesManagement.sln
src\FastSocieties.WinForms\FastSocieties.WinForms.csproj
database\schema.sql
database\seed.sql
docs\FAST-Societies-Management-System-Report.docx
```

## 2. Required Software

For running from source code, install:

1. Windows 10 or Windows 11
2. .NET 9 SDK
3. PowerShell or Windows Terminal

SQL Server is optional. The app works without SQL Server by saving demo data locally in a JSON file.

## 3. Run Without SQL Server

This is the easiest method for demo and viva.

1. Extract the ZIP.
2. Open PowerShell in the extracted project folder.
3. Run these commands:

```powershell
dotnet restore FastSocietiesManagement.sln
dotnet build FastSocietiesManagement.sln
dotnet run --project src\FastSocieties.WinForms\FastSocieties.WinForms.csproj
```

The application window should open.

## 4. Demo Login Accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@fast.edu.pk | admin123 |
| Society Head | head@fast.edu.pk | head123 |
| Student | student@fast.edu.pk | student123 |

You can also create a new account from the top login panel.

## 5. Where New Accounts Are Saved

By default, the app saves accounts and all demo changes here:

```text
%LOCALAPPDATA%\FastSocietiesManagementSystem\data.json
```

This means new accounts remain available after closing and reopening the app on the same PC.

To reset all demo data, close the app and delete this file:

```powershell
Remove-Item "$env:LOCALAPPDATA\FastSocietiesManagementSystem\data.json" -Force
```

The next run will recreate the original seeded demo data.

## 6. Optional: Run With SQL Server

Use this only if the evaluator specifically wants SQL Server connected.

Requirements:

1. SQL Server or SQL Server Express
2. SQL Server command line tool `sqlcmd`
3. A reachable SQL Server instance, for example `.\SQLEXPRESS`

From the project folder, run:

```powershell
sqlcmd -S .\SQLEXPRESS -E -i database\schema.sql
sqlcmd -S .\SQLEXPRESS -E -i database\seed.sql
```

Then set the connection string and run the app:

```powershell
$env:FAST_SMS_CONNECTION = "Server=.\SQLEXPRESS;Database=FastSocietiesDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project src\FastSocieties.WinForms\FastSocieties.WinForms.csproj
```

If SQL Server is not required, do not set `FAST_SMS_CONNECTION`.

## 7. Optional: Create an EXE Folder for Another PC

On the development PC, run this command from the project folder:

```powershell
dotnet publish src\FastSocieties.WinForms\FastSocieties.WinForms.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The published app will be created here:

```text
src\FastSocieties.WinForms\bin\Release\net9.0-windows\win-x64\publish
```

Copy the whole `publish` folder to the other PC and run:

```text
FastSocieties.WinForms.exe
```

This self-contained publish includes the .NET runtime, so the other PC usually does not need the .NET SDK installed.

## 8. Common Problems

| Problem | Fix |
|---|---|
| `dotnet` is not recognized | Install the .NET 9 SDK and reopen PowerShell |
| App opens but new account is missing after restart | Make sure the app can write to `%LOCALAPPDATA%\FastSocietiesManagementSystem` |
| SQL login/connection error | Run without `FAST_SMS_CONNECTION`, or check SQL Server instance name |
| Build fails after extracting ZIP | Run `dotnet restore FastSocietiesManagement.sln` first |
| Old demo data appears | Delete `%LOCALAPPDATA%\FastSocietiesManagementSystem\data.json` to reset |

## 9. Quick Viva Demo Flow

1. Run the app.
2. Log in as `student@fast.edu.pk` / `student123`.
3. Browse societies and apply for membership.
4. Register for an approved event and view the ticket.
5. Log in as `head@fast.edu.pk` / `head123`.
6. Approve or reject membership requests.
7. Create a new event and assign a task.
8. Log in as `admin@fast.edu.pk` / `admin123`.
9. Approve events, manage societies, and view reports.
