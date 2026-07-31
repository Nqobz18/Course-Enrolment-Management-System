/* ======================================================================
   Course Enrolment Management System
   Database creation script (SQL Server)
   ====================================================================== */

IF DB_ID('CourseEnrolmentDB') IS NULL
BEGIN
    CREATE DATABASE CourseEnrolmentDB;
END
GO

USE CourseEnrolmentDB;
GO

/* ----------------------------------------------------------------------
   Table: Courses (degree programmes)
   ---------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Courses', 'U') IS NOT NULL DROP TABLE dbo.Courses;
GO

CREATE TABLE dbo.Courses
(
    CourseID     INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode   NVARCHAR(10)  NOT NULL UNIQUE,
    CourseName   NVARCHAR(100) NOT NULL,
    Faculty      NVARCHAR(100) NOT NULL,
    DurationYears INT          NOT NULL DEFAULT 3,
    Capacity     INT           NOT NULL DEFAULT 50
);
GO

/* ----------------------------------------------------------------------
   Table: Students
   ---------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students
(
    StudentID    INT IDENTITY(1,1) PRIMARY KEY,
    StudentNumber NVARCHAR(20) NOT NULL UNIQUE,
    FirstName    NVARCHAR(50) NOT NULL,
    LastName     NVARCHAR(50) NOT NULL,
    Email        NVARCHAR(100) NOT NULL,
    PhoneNumber  NVARCHAR(20)  NULL,
    DateOfBirth  DATE          NULL,
    RegisteredOn DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);
GO

/* ----------------------------------------------------------------------
   Table: Enrolments (many-to-many: Students <-> Courses)
   ---------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Enrolments', 'U') IS NOT NULL DROP TABLE dbo.Enrolments;
GO

CREATE TABLE dbo.Enrolments
(
    EnrolmentID  INT IDENTITY(1,1) PRIMARY KEY,
    StudentID    INT NOT NULL,
    CourseID     INT NOT NULL,
    EnrolmentDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Status       NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CONSTRAINT FK_Enrolments_Students FOREIGN KEY (StudentID) REFERENCES dbo.Students(StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Enrolments_Courses  FOREIGN KEY (CourseID)  REFERENCES dbo.Courses(CourseID)  ON DELETE CASCADE,
    CONSTRAINT UQ_Student_Course UNIQUE (StudentID, CourseID)
);
GO

/* ----------------------------------------------------------------------
   Seed data
   ---------------------------------------------------------------------- */
INSERT INTO dbo.Courses (CourseCode, CourseName, Faculty, DurationYears, Capacity) VALUES
('BSCIT',  'BSc Information Technology',        'Natural and Agricultural Sciences', 3, 60),
('BCOMACC','BCom Accounting',                   'Economic and Management Sciences',  3, 80),
('BENGCE', 'BEng Civil Engineering',            'Engineering',                       4, 50),
('BAHUM',  'BA Humanities',                     'Humanities',                        3, 100);
GO

INSERT INTO dbo.Students (StudentNumber, FirstName, LastName, Email, PhoneNumber, DateOfBirth) VALUES
('30123456', 'Princess', 'Makola',  'nqobilem0618@gmail.com', '0812086317', '2004-06-18'),
('30234567', 'Thabo',    'Nkosi',   'thabo.nkosi@example.com', '0823456789', '2003-11-02'),
('30345678', 'Lerato',   'Dlamini', 'lerato.dlamini@example.com', '0734567890', '2004-02-14');
GO

INSERT INTO dbo.Enrolments (StudentID, CourseID, Status) VALUES
(1, 1, 'Active'),
(2, 2, 'Active'),
(3, 1, 'Active');
GO
