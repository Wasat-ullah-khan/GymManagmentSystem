/*==============================================================
  Gym Management System
  Migration Script - 002
  Description:
    Adds FaceEncoding and FaceEnrolledAt columns to Member table
    for facial recognition feature.
  
  Run this AFTER 001_InitializeDatabase.sql
==============================================================*/

USE GymManagementDB;
GO

ALTER TABLE Member
ADD FaceEncoding   VARBINARY(MAX) NULL,
    FaceEnrolledAt DATETIME       NULL;
GO

PRINT 'Migration 002: FaceEncoding columns added to Member table.';
GO
