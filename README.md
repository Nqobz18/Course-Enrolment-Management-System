# Course Enrolment Management System

A Windows Forms desktop application for managing student enrolment and
degree programme (course) administration, built with C# and SQL Server.

Developed as an academic project demonstrating CRUD operations, database
connectivity, and object-oriented programming principles.

## Features

- **Student management** — add, edit, delete, and list student records.
- **Course management** — add, edit, delete, and list degree programmes,
  including capacity tracking.
- **Enrolment management** — enrol a student into a course with validation
  (prevents duplicate enrolments and enforces course capacity), view all
  enrolments, and cancel an enrolment.
- Parameterised SQL queries throughout (no string-concatenated SQL) to
  prevent SQL injection.

## Tech stack

- C# / .NET 8 (Windows Forms)
- SQL Server (via `Microsoft.Data.SqlClient`)
- Object-oriented design: `Models/` (data classes), `Data/` (database
  access layer), `Forms/` (UI + event handling)

## Project structure

```
CourseEnrolmentManagementSystem/
├── CourseEnrolmentManagementSystem.sln
├── CourseEnrolmentManagementSystem/
│   ├── CourseEnrolmentManagementSystem.csproj
│   ├── Program.cs                 # application entry point
│   ├── App.config                 # SQL Server connection string
│   ├── Models/
│   │   ├── Student.cs
│   │   ├── Course.cs
│   │   └── Enrolment.cs
│   ├── Data/
│   │   └── DatabaseHelper.cs      # all CRUD + validation logic
│   └── Forms/
│       ├── MainForm.cs / .Designer.cs        # dashboard / navigation
│       ├── StudentForm.cs / .Designer.cs     # student CRUD
│       ├── CourseForm.cs / .Designer.cs      # course CRUD
│       └── EnrolmentForm.cs / .Designer.cs   # enrol / cancel enrolments
├── Database/
│   └── CourseEnrolmentDB.sql      # schema + seed data
└── README.md
```

## Prerequisites

- Windows 10/11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the
  **.NET desktop development** workload (includes Windows Forms support)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (installed
  automatically with the workload above)
- SQL Server — any of the following work:
  - SQL Server Express / Developer edition
  - LocalDB (bundled with Visual Studio)
  - SQL Server Management Studio (SSMS), useful for running the schema script

## Setup

### 1. Create the database

Open `Database/CourseEnrolmentDB.sql` in SQL Server Management Studio (or
the SQL Server extension in VS Code / Azure Data Studio) and execute it
against your SQL Server instance. This creates the `CourseEnrolmentDB`
database with the `Students`, `Courses`, and `Enrolments` tables, plus a
few sample rows so the app has data to show on first run.

### 2. Point the app at your SQL Server instance

Open `CourseEnrolmentManagementSystem/App.config` and update the
connection string's `Server` value to match your instance, e.g.:

```xml
<add name="CourseEnrolmentDB"
     connectionString="Server=localhost\SQLEXPRESS;Database=CourseEnrolmentDB;Trusted_Connection=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

Common values for `Server`:
- `localhost\SQLEXPRESS` — SQL Server Express, default instance name
- `(localdb)\MSSQLLocalDB` — LocalDB
- `.` or `localhost` — default (unnamed) local instance

### 3. Open and run

1. Open `CourseEnrolmentManagementSystem.sln` in Visual Studio.
2. Let NuGet restore the `Microsoft.Data.SqlClient` and
   `System.Configuration.ConfigurationManager` packages (happens
   automatically on build).
3. Press **F5** (or **Debug → Start Debugging**) to run.

Alternatively, from a command prompt with the .NET 8 SDK installed:

```cmd
cd CourseEnrolmentManagementSystem
dotnet restore
dotnet run
```

## Using the app

- The main window shows a database connection status and three buttons:
  **Manage Students**, **Manage Courses**, and **Manage Enrolments**.
- Each management window has a grid of existing records, a form for
  add/edit, and Add / Update / Delete / Clear buttons.
- In **Manage Enrolments**, pick a student and a course from the dropdowns
  and click **Enrol Student**. The app blocks the enrolment (with a
  message) if the student is already enrolled in that course or if the
  course is already at capacity.

## Notes

- This is a learning/academic project; the connection string uses Windows
  Trusted Connection (integrated security) by default rather than a
  stored username/password.
- For production use, consider adding authentication, more granular error
  handling, and unit tests around `DatabaseHelper`.
