-- Execute this script in SQL Server Management Studio (SSMS) first
-- to create the database and tables

-- 1. Create the database (if it doesn't exist)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'StudentInformationSystem')
BEGIN
    CREATE DATABASE StudentInformationSystem;
END
GO

USE StudentInformationSystem;
GO

-- 2. Create a table for Roles (for role-based access control)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE Roles (
        RoleID INT PRIMARY KEY IDENTITY(1,1),
        RoleName NVARCHAR(50) NOT NULL,
        Description NVARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

-- 3. Create a table for Users (for authentication and authorization)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Phone NVARCHAR(20),
        RoleID INT NOT NULL,
        IsActive BIT DEFAULT 1,
        LastLogin DATETIME,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
    );
END
GO

-- 4. Create a table for Permissions
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Permissions')
BEGIN
    CREATE TABLE Permissions (
        PermissionID INT PRIMARY KEY IDENTITY(1,1),
        PermissionName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

-- 5. Create a junction table for Role-Permission mapping
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RolePermissions')
BEGIN
    CREATE TABLE RolePermissions (
        RolePermissionID INT PRIMARY KEY IDENTITY(1,1),
        RoleID INT NOT NULL,
        PermissionID INT NOT NULL,
        CreatedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (RoleID) REFERENCES Roles(RoleID),
        FOREIGN KEY (PermissionID) REFERENCES Permissions(PermissionID)
    );
END
GO

-- 6. Create a table for Students
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
BEGIN
    CREATE TABLE Students (
        StudentID INT PRIMARY KEY IDENTITY(1,1),
        StudentCode NVARCHAR(20) NOT NULL UNIQUE,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        DateOfBirth DATE NOT NULL,
        Gender NVARCHAR(10),
        Address NVARCHAR(255),
        City NVARCHAR(50),
        State NVARCHAR(50),
        Country NVARCHAR(50),
        PostalCode NVARCHAR(20),
        Phone NVARCHAR(20),
        Email NVARCHAR(100),
        AdmissionDate DATE NOT NULL,
        ParentGuardianName NVARCHAR(100),
        ParentGuardianPhone NVARCHAR(20),
        ParentGuardianEmail NVARCHAR(100),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE(),
        CreatedBy INT,
        UpdatedBy INT,
        FOREIGN KEY (CreatedBy) REFERENCES Users(UserID),
        FOREIGN KEY (UpdatedBy) REFERENCES Users(UserID)
    );
END
GO

-- 7. Create a table for Student Attendance
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudentAttendance')
BEGIN
    CREATE TABLE StudentAttendance (
        AttendanceID INT PRIMARY KEY IDENTITY(1,1),
        StudentID INT NOT NULL,
        Date DATE NOT NULL,
        Status NVARCHAR(20) NOT NULL,
        Notes NVARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE(),
        CreatedBy INT,
        FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
        FOREIGN KEY (CreatedBy) REFERENCES Users(UserID)
    );
END
GO

-- 8. Create a table for Subjects
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Subjects')
BEGIN
    CREATE TABLE Subjects (
        SubjectID INT PRIMARY KEY IDENTITY(1,1),
        SubjectName NVARCHAR(100) NOT NULL,
        SubjectCode NVARCHAR(20) NOT NULL UNIQUE,
        Description NVARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

-- 9. Create a table for Terms
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Terms')
BEGIN
    CREATE TABLE Terms (
        TermID INT PRIMARY KEY IDENTITY(1,1),
        TermName NVARCHAR(50) NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

-- 10. Create a table for Academic Records
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AcademicRecords')
BEGIN
    CREATE TABLE AcademicRecords (
        RecordID INT PRIMARY KEY IDENTITY(1,1),
        StudentID INT NOT NULL,
        SubjectID INT NOT NULL,
        TermID INT NOT NULL,
        Grade DECIMAL(5,2),
        Comments NVARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE(),
        CreatedBy INT,
        FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
        FOREIGN KEY (SubjectID) REFERENCES Subjects(SubjectID),
        FOREIGN KEY (TermID) REFERENCES Terms(TermID),
        FOREIGN KEY (CreatedBy) REFERENCES Users(UserID)
    );
END
GO

-- 11. Create a table for Student Documents
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudentDocuments')
BEGIN
    CREATE TABLE StudentDocuments (
        DocumentID INT PRIMARY KEY IDENTITY(1,1),
        StudentID INT NOT NULL,
        DocumentType NVARCHAR(50) NOT NULL,
        DocumentPath NVARCHAR(255) NOT NULL,
        UploadedAt DATETIME DEFAULT GETDATE(),
        UploadedBy INT,
        FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
        FOREIGN KEY (UploadedBy) REFERENCES Users(UserID)
    );
END
GO

-- 12. Create a table for Audit Logs
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        LogID INT PRIMARY KEY IDENTITY(1,1),
        UserID INT,
        Action NVARCHAR(50) NOT NULL,
        TableName NVARCHAR(50) NOT NULL,
        RecordID INT,
        OldValue NVARCHAR(MAX),
        NewValue NVARCHAR(MAX),
        ActionDate DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
    );
END
GO

-- 13. Insert sample data for Roles
IF NOT EXISTS (SELECT * FROM Roles)
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES
    ('Administrator', 'Full system access'),
    ('Teacher', 'Access to student records and grades'),
    ('Parent', 'Access to own children information'),
    ('Student', 'Access to own information');
END
GO

-- 14. Insert sample user (Password: Admin@123 - hashed)
IF NOT EXISTS (SELECT * FROM Users)
BEGIN
    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, RoleID) VALUES
    ('admin', '$2a$11$YourHashedPasswordHere', 'admin@school.com', 'System', 'Administrator', 1);
END
GO

-- 15. Insert sample students
IF NOT EXISTS (SELECT * FROM Students)
BEGIN
    INSERT INTO Students (StudentCode, FirstName, LastName, DateOfBirth, Gender, Email, Phone, AdmissionDate, ParentGuardianName, ParentGuardianPhone, ParentGuardianEmail) VALUES
    ('STU000001', 'Sokchea', 'NAN', '2005-03-15', 'Male', 'sokchea@example.com', '012345678', '2020-08-01', 'Parent NAN', '012987654', 'parent@example.com'),
    ('STU000002', 'Dara', 'CHEA', '2006-08-22', 'Female', 'dara@example.com', '012345679', '2021-08-01', 'Parent CHEA', '012987655', 'parent2@example.com'),
    ('STU000003', 'Pisey', 'LIM', '2005-11-10', 'Male', 'pisey@example.com', '012345680', '2020-08-01', 'Parent LIM', '012987656', 'parent3@example.com');
END
GO

PRINT 'Database setup completed successfully!';
