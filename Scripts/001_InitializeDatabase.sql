/*==============================================================
  Gym Management System
  Database Initialization Script
  Version: 1.0
  Description:
    - Creates GymManagementDB
    - Creates User table
    - Creates Member table
    - Inserts 1 Admin user
    - Inserts 2 Test Members
  
  NOTE:
    PasswordHash currently stores plain text ("Admin123")
    for development purposes only.
    Replace with a BCrypt hash before production.
==============================================================*/

--==============================================================
-- Create Database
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
-- USER TABLE
--==============================================================
CREATE TABLE [User]
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL 
        CHECK (Role IN ('Admin', 'Receptionist')),
    Status NVARCHAR(20) NOT NULL 
        DEFAULT 'Active' 
        CHECK (Status IN ('Active', 'Inactive')),
    CreatedAt DATETIME NOT NULL 
        DEFAULT GETDATE(),
    LastLogin DATETIME NULL
);
GO

--==============================================================
-- MEMBER TABLE
--==============================================================
CREATE TABLE Member
(
    MemberID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Gender NVARCHAR(10) NOT NULL 
        CHECK (Gender IN ('Male', 'Female', 'Other')),
    DateOfBirth DATE NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    CNIC NVARCHAR(20) NULL,
    JoinDate DATE NOT NULL 
        DEFAULT GETDATE(),
    PhotoPath NVARCHAR(255) NULL,
    FingerprintTemplate VARBINARY(MAX) NULL,
    Status NVARCHAR(20) NOT NULL 
        DEFAULT 'Active' 
        CHECK (Status IN ('Active', 'Inactive')),
    CreatedAt DATETIME NOT NULL 
        DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

--==============================================================
-- INSERT ADMIN USER
--==============================================================
INSERT INTO [User] 
    (Username, PasswordHash, FullName, Role, Status)
VALUES 
    ('admin', 'Admin123', 'System Administrator', 'Admin', 'Active');
GO

--==============================================================
-- INSERT TEST MEMBERS
--==============================================================
INSERT INTO Member 
    (FirstName, LastName, Gender, DateOfBirth, Phone, Email, CNIC, JoinDate, PhotoPath, FingerprintTemplate, Status)
VALUES 
    ('Test', '1', 'Male', '2002-01-01', '03001234567', 'test1@gmail.com', '12345-1234567-1', GETDATE(), NULL, NULL, 'Active'),
    ('Test', '2', 'Male', '2001-01-01', '03111234568', 'test2@gmail.com', '54321-7654321-9', GETDATE(), NULL, NULL, 'Active');
GO

--==============================================================
-- VERIFY DATA
--==============================================================
SELECT * FROM [User];
SELECT * FROM Member;
GO
