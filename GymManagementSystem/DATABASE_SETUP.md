# Database Setup Instructions

This project requires a SQL Server database to run. If you are cloning this project for the first time, you need to set up the database and create the required tables.

## 1. Database Connection

The application expects a SQL Server database named `GymManagementDB`. 
You can update the connection string in `DatabaseHelper.cs` (located in `GymManagementSystem/Database/DatabaseHelper.cs`) to match your local SQL Server instance name.

```csharp
private const string ConnectionString =
    "Server=YOUR_SERVER_NAME;" +
    "Database=GymManagementDB;" +
    "Integrated Security=True;" +
    "Encrypt=True;" +
    "TrustServerCertificate=True;";
```

## 2. Exercise Library Table

To use the Exercise Library module, you must create the `Exercise` table. 

Open SQL Server Management Studio (SSMS), connect to your server, open a **New Query**, and execute the following SQL script:

```sql
USE GymManagementDB;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Exercise]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Exercise](
        [ExerciseID] [int] IDENTITY(1,1) NOT NULL,
        [ExerciseName] [nvarchar](255) NOT NULL,
        [MuscleGroup] [nvarchar](100) NOT NULL,
        [Difficulty] [nvarchar](50) NOT NULL,
        [Equipment] [nvarchar](100) NOT NULL,
        [Instructions] [nvarchar](max) NOT NULL,
        [VideoURL] [nvarchar](2048) NULL,
        [IsActive] [bit] NOT NULL CONSTRAINT [DF_Exercise_IsActive] DEFAULT ((1)),
        [CreatedAt] [datetime] NOT NULL CONSTRAINT [DF_Exercise_CreatedAt] DEFAULT (getdate()),
        [UpdatedAt] [datetime] NULL,
        CONSTRAINT [PK_Exercise] PRIMARY KEY CLUSTERED 
        (
            [ExerciseID] ASC
        )
    );

    -- Insert some initial dummy data
    INSERT INTO [dbo].[Exercise] (ExerciseName, MuscleGroup, Difficulty, Equipment, Instructions, VideoURL, IsActive)
    VALUES 
    ('Push Up', 'Chest', 'Beginner', 'Body Weight', 'Place your hands on the floor, shoulder-width apart. Lower your body until your chest touches the floor, then push back up.', NULL, 1),
    ('Pull Up', 'Back', 'Intermediate', 'Pull-up Bar', 'Hang from the bar with an overhand grip. Pull yourself up until your chin clears the bar, then lower back down.', NULL, 1),
    ('Squat', 'Legs', 'Beginner', 'Body Weight', 'Stand with feet shoulder-width apart. Lower your hips as if sitting in a chair, keeping your back straight.', NULL, 1),
    ('Bench Press', 'Chest', 'Intermediate', 'Barbell', 'Lie on a flat bench. Unrack the bar, lower it to your mid-chest, and press it back up to full extension.', NULL, 1);
END
GO
```

Once this script is executed successfully, the application will be able to load, add, edit, and delete exercises without crashing.
