# Database Setup

## Quick Start (New Developer)

Run **one script** in SSMS:

```
Scripts/000_FullSetup.sql
```

This creates the database, all tables, and seeds default data.

## Step-by-Step (Existing Setup)

If you already have the DB and need to apply individual migrations:

```
Scripts/StepByStep/001_InitializeDatabase.sql
Scripts/StepByStep/002_AddFacialRecognition.sql
```

Run in order.

## Default Login

- Username: `admin`
- Password: `Admin123`

## Connection String

Update `DatabaseHelper.cs` in the `Database/` folder:

```csharp
"Server=YOUR_SERVER_NAME;Database=GymManagementDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
```

Common server names: `.` · `localhost` · `.\SQLEXPRESS` · your machine name

## Future Migrations

New features = new script in `Scripts/StepByStep/`. Run them in order and update `000_FullSetup.sql` to include the new changes.
