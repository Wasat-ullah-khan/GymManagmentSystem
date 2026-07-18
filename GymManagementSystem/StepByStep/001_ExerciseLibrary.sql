--==============================================================
-- STEP 1: Create Exercise Table
--==============================================================
IF OBJECT_ID('Exercise', 'U') IS NOT NULL
BEGIN
    DROP TABLE Exercise;
END
GO

CREATE TABLE Exercise
(
    ExerciseID   INT IDENTITY(1,1) PRIMARY KEY,
    ExerciseName NVARCHAR(100) NOT NULL UNIQUE,
    MuscleGroup  NVARCHAR(50)  NOT NULL, -- Chest, Back, Legs, Shoulders, Arms, Core, Cardio, Full Body
    Difficulty   NVARCHAR(20)  NOT NULL CHECK (Difficulty IN ('Beginner', 'Intermediate', 'Advanced')),
    Equipment    NVARCHAR(50)  NOT NULL, -- Body Weight, Dumbbell, Barbell, Machine, Cable, Resistance Band, Kettlebell, Medicine Ball
    Instructions NVARCHAR(MAX) NOT NULL,
    VideoURL     NVARCHAR(255) NULL,
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
    UpdatedAt    DATETIME      NULL
);
GO

--==============================================================
-- STEP 2: Seed Initial Exercises
--==============================================================
INSERT INTO Exercise (ExerciseName, MuscleGroup, Difficulty, Equipment, Instructions, VideoURL, IsActive)
VALUES
    ('Barbell Bench Press', 'Chest', 'Intermediate', 'Barbell', 'Lie flat on a bench, grip the barbell slightly wider than shoulder width, lower it to your chest, and push it back up.', 'https://www.youtube.com/watch?v=rT7DgCr-3ps', 1),
    ('Dumbbell Goblet Squat', 'Legs', 'Beginner', 'Dumbbell', 'Hold a dumbbell vertically by one end against your chest. Drop into a squat position keeping your chest up and push back up.', 'https://www.youtube.com/watch?v=MeIiGibTCIk', 1),
    ('Body Weight Pull-Ups', 'Back', 'Advanced', 'Body Weight', 'Grip the pull-up bar with palms facing away. Pull your body up until your chin clears the bar, then slowly lower yourself.', 'https://www.youtube.com/watch?v=eGo4IYlbE5g', 1);
GO
