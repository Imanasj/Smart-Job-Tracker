-- ============================================================
--  SmartJobTracker — Deliverable III
--  4 tables: Roles, Users, Applications, Interviews
-- ============================================================

-- Create the database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'JobTrackerDb')
    CREATE DATABASE JobTrackerDb;
GO

USE JobTrackerDb;
GO

-- Roles table (NEW in Deliverable III) — lookup table, 1:M Roles -> Users
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
CREATE TABLE Roles (
    RoleId   INT          IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(20) NOT NULL UNIQUE
);
GO

-- Users table (RoleId added in Deliverable III)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
CREATE TABLE Users (
    UserId       INT          IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    RoleId       INT           NOT NULL DEFAULT 2
        REFERENCES Roles(RoleId)
);
GO

--  Applications table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Applications')
CREATE TABLE Applications (
    ApplicationId INT          IDENTITY(1,1) PRIMARY KEY,
    CompanyName   NVARCHAR(100) NOT NULL,
    JobTitle      NVARCHAR(100) NOT NULL,
    DateApplied   DATE          NOT NULL,
    Status        NVARCHAR(50)  NOT NULL DEFAULT 'Applied',
    Notes         NVARCHAR(500)     NULL,
    UserId        INT           NOT NULL
        REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

--  Interviews table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Interviews')
CREATE TABLE Interviews (
    InterviewId   INT          IDENTITY(1,1) PRIMARY KEY,
    ApplicationId INT          NOT NULL
        REFERENCES Applications(ApplicationId) ON DELETE CASCADE,
    InterviewDate DATETIME     NOT NULL,
    InterviewType NVARCHAR(50) NOT NULL,
    Notes         NVARCHAR(500)    NULL
);
GO

--  Seed default roles
IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Admin')
    INSERT INTO Roles (RoleName) VALUES ('Admin');
IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'User')
    INSERT INTO Roles (RoleName) VALUES ('User');
GO

--  Seed one default Admin account (Login module: User/Admin)
-- Login: admin@jobtracker.com / admin123
IF NOT EXISTS (SELECT * FROM Users WHERE Email = 'admin@jobtracker.com')
    INSERT INTO Users (FullName, Email, PasswordHash, RoleId)
    SELECT 'System Administrator', 'admin@jobtracker.com', 'admin123', RoleId
    FROM Roles WHERE RoleName = 'Admin';
GO

-- ============================================================
-- — CRUD Examples 
-- ============================================================

-- INSERT a regular user (defaults to "User" role)
-- INSERT INTO Users (FullName, Email, PasswordHash, RoleId)
-- SELECT 'Iman Mohammad', 'iman@test.com', 'pass123', RoleId FROM Roles WHERE RoleName='User';

-- INSERT an application
-- INSERT INTO Applications (CompanyName, JobTitle, DateApplied, Status, Notes, UserId)
-- VALUES ('Google', 'Software Developer', GETDATE(), 'Applied', 'Referral from friend', 1);

-- SELECT applications for a user with keyword filter
-- SELECT ApplicationId, CompanyName, JobTitle, DateApplied, Status, Notes
-- FROM Applications
-- WHERE UserId = 1
-- AND (CompanyName LIKE '%Google%' OR JobTitle LIKE '%Google%')
-- ORDER BY DateApplied DESC;

-- UPDATE status
-- UPDATE Applications SET Status = 'Interview' WHERE ApplicationId = 1;

-- DELETE application (interviews cascade-deleted)
-- DELETE FROM Applications WHERE ApplicationId = 1;

-- INSERT an interview
-- INSERT INTO Interviews (ApplicationId, InterviewDate, InterviewType, Notes)
-- VALUES (1, '2026-06-20 10:00:00', 'Phone Screen', 'Recruiter call');

-- SELECT all interviews for a user (JOIN)
-- SELECT i.InterviewId, i.ApplicationId, a.CompanyName, a.JobTitle,
--        i.InterviewDate, i.InterviewType, i.Notes
-- FROM Interviews i
-- INNER JOIN Applications a ON i.ApplicationId = a.ApplicationId
-- WHERE a.UserId = 1
-- ORDER BY i.InterviewDate DESC;

-- UPDATE interview
-- UPDATE Interviews SET InterviewDate = '2026-06-21 14:00:00', InterviewType = 'Video Call'
-- WHERE InterviewId = 1;

-- DELETE interview
-- DELETE FROM Interviews WHERE InterviewId = 1;

-- Summary Report: status counts (per user)
-- SELECT Status, COUNT(*) AS Total FROM Applications WHERE UserId = 1 GROUP BY Status;

-- Summary Report: status counts (system-wide, Admin)
-- SELECT Status, COUNT(*) AS Total FROM Applications GROUP BY Status;

-- Exception Report: stale applications (>14 days, still "Applied", no interview booked)
-- SELECT a.ApplicationId, a.CompanyName, a.JobTitle, a.DateApplied,
--        DATEDIFF(DAY, a.DateApplied, GETDATE()) AS DaysSinceApplied
-- FROM Applications a
-- WHERE a.UserId = 1 AND a.Status = 'Applied'
--   AND DATEDIFF(DAY, a.DateApplied, GETDATE()) > 14
--   AND NOT EXISTS (SELECT 1 FROM Interviews i WHERE i.ApplicationId = a.ApplicationId);

-- Admin Report: every user with their role and application count
-- SELECT u.UserId, u.FullName, u.Email, r.RoleName,
--        (SELECT COUNT(*) FROM Applications ap WHERE ap.UserId = u.UserId) AS TotalApplications
-- FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId;

PRINT 'JobTrackerDb (Deliverable III) setup complete.';
GO
