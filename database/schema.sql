-- Schema for the LoginApp demo (reconstructed from the columns the code reads and writes).
-- Run in SSMS against (localdb)\MSSQLLocalDB, then run UpdatedPasswordsToMD5.sql if needed.

CREATE DATABASE LoginAppDB;
GO
USE LoginAppDB;
GO

CREATE TABLE Users (
    UserID      INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(150) NOT NULL UNIQUE,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Password    NVARCHAR(100) NOT NULL,   -- MD5 hash (32 hex chars); see README for limitations
    CreatedDate DATETIME      NOT NULL DEFAULT GETDATE()
);
GO
