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
    ('Push Up', 'Chest', 'Beginner', 'Body Weight', 'Place your hands on the floor...', NULL, 1),
    ('Pull Up', 'Back', 'Intermediate', 'Pull-up Bar', 'Hang from the bar...', NULL, 1),
    ('Squat', 'Legs', 'Beginner', 'Body Weight', 'Stand with feet shoulder-width apart...', NULL, 1),
    ('Bench Press', 'Chest', 'Intermediate', 'Barbell', 'Lie on a flat bench...', NULL, 1);
END
GO
