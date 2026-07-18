/*==============================================================
  Gym Management System
  FULL SETUP SCRIPT — Run this once as a new developer.
  Combines all migration scripts in order.

  What this does:
    1. Creates GymManagementDB (drops existing if any)
    2. Creates User and Member tables
    3. Inserts admin user and 2 test members
    4. Adds FaceEncoding columns for facial recognition

  Default Login:
    Username: admin
    Password: Admin123

  NOTE: PasswordHash is plain text for development only.
==============================================================*/

--==============================================================
-- STEP 1: Create Database
--==============================================================
IF DB_ID('GymManagementDB') IS NOT NULL
BEGIN
    ALTER DATABASE GymManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GymManagementDB;
END
GO

CREATE DATABASE GymManagementDB;
GO

USE GymManagementDB;
GO

--==============================================================
-- STEP 2: User Table
--==============================================================
CREATE TABLE [User]
(
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(20)  NOT NULL CHECK (Role IN ('Admin', 'Receptionist')),
    Status       NVARCHAR(20)  NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive')),
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
    LastLogin    DATETIME      NULL
);
GO

--==============================================================
-- STEP 3: Member Table
--==============================================================
CREATE TABLE Member
(
    MemberID            INT IDENTITY(1,1) PRIMARY KEY,
    FirstName           NVARCHAR(50)  NOT NULL,
    LastName            NVARCHAR(50)  NOT NULL,
    Gender              NVARCHAR(10)  NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
    DateOfBirth         DATE          NOT NULL,
    Phone               NVARCHAR(20)  NOT NULL,
    Email               NVARCHAR(100) NULL,
    CNIC                NVARCHAR(20)  NULL,
    JoinDate            DATE          NOT NULL DEFAULT GETDATE(),
    PhotoPath           NVARCHAR(255) NULL,
    FingerprintTemplate VARBINARY(MAX) NULL,
    FaceEncoding        VARBINARY(MAX) NULL,
    FaceEnrolledAt      DATETIME      NULL,
    Status              NVARCHAR(20)  NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive')),
    CreatedAt           DATETIME      NOT NULL DEFAULT GETDATE(),
    UpdatedAt           DATETIME      NULL
);
GO

--==============================================================
-- STEP 4: Seed Admin User
--==============================================================
INSERT INTO [User] (Username, PasswordHash, FullName, Role, Status)
VALUES ('admin', 'Admin123', 'System Administrator', 'Admin', 'Active');
GO

--==============================================================
-- STEP 5: Seed Test Members
--==============================================================
INSERT INTO Member (FirstName, LastName, Gender, DateOfBirth, Phone, Email, CNIC, JoinDate, Status)
VALUES
    ('Test', 'One',  'Male', '2002-01-01', '03001234567', 'test1@gmail.com', '12345-1234567-1', GETDATE(), 'Active'),
    ('Test', 'Two',  'Male', '2001-01-01', '03111234568', 'test2@gmail.com', '54321-7654321-9', GETDATE(), 'Active');
GO

--==============================================================
-- VERIFY
--==============================================================
SELECT * FROM [User];
SELECT * FROM Member;
GO

PRINT '===== GymManagementDB setup complete =====';
GO
