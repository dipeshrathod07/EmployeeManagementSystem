CREATE DATABASE EmployeeManagementDB;
GO

USE EmployeeManagementDB;
GO

-- Users Table
CREATE TABLE Users (
    Id INT IDENTITY (1, 1) PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE ()
);
GO

-- Employees Table
CREATE TABLE Employees (
    Id INT IDENTITY (1, 1) PRIMARY KEY,
    EmployeeName VARCHAR(150) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    MobileNumber VARCHAR(15) NOT NULL,
    Department VARCHAR(100) NOT NULL,
    Designation VARCHAR(100) NOT NULL,
    JoiningDate DATE NOT NULL,
    Address VARCHAR(300) NULL,
    Gender VARCHAR(20) NULL,
    Salary DECIMAL(12, 2) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE (),
    ModifiedDate DATETIME NULL
);
GO

-- Insert Default Admin
-- Insert Default Admin
IF NOT EXISTS (
    SELECT 1
    FROM Users
    WHERE
        Email = 'admin@gmail.com'
)
BEGIN
INSERT INTO
    Users (
        Username,
        Email,
        PasswordHash,
        IsActive
    )
VALUES (
        'Admin',
        'admin@gmail.com',
        '$2a$11$wKi83PvIpIn13aiI1hyeD.3VqJouRJOtBH48gb8ciXb2bVq6qhoRW',
        1
    );

END