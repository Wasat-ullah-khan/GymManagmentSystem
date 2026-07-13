# Database Setup

## Quick Start

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Open `Scripts/001_InitializeDatabase.sql`
4. Execute the script (F5)

This will create the `GymManagementDB` database with:
- User table (1 admin user)
- Member table (2 test members)

## Default Login

- **Username**: `admin`
- **Password**: `Admin123`

## Connection String

Update your `App.config` with:

```xml
<connectionStrings>
  <add name="GymDB" 
       connectionString="Server=YOUR_SERVER;Database=GymManagementDB;Integrated Security=true;" 
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

Replace `YOUR_SERVER` with:
- `localhost` or `.` (local default instance)
- `.\SQLEXPRESS` (SQL Server Express)
- Your actual server name

## Future Scripts

As features are added, new scripts will appear in the `Scripts/` folder:
- `002_AddAttendance.sql`
- `003_AddMembership.sql`
- etc.

Run them in order to keep your database up to date.
