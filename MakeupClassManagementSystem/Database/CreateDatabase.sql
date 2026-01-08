-- Makeup Class Management System Database Schema
-- Created for Microsoft SQL Server

-- Drop Database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'MakeupClassManagementDB')
BEGIN
    ALTER DATABASE MakeupClassManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MakeupClassManagementDB;
END
GO

-- Create Database
CREATE DATABASE MakeupClassManagementDB;
GO

USE MakeupClassManagementDB;
GO

-- Create Users Table
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    UserType NVARCHAR(20) NOT NULL CHECK (UserType IN ('Admin', 'Teacher', 'Student')),
    Phone NVARCHAR(20),
    Address NVARCHAR(200),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 0 -- 0 = Pending/Inactive, 1 = Active
);

-- Create Teachers Table
CREATE TABLE Teachers (
    TeacherID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Department NVARCHAR(100),
    Qualification NVARCHAR(100),
    Experience NVARCHAR(50),
    Specialization NVARCHAR(100)
);

-- Create Students Table
CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    StudentID_Number NVARCHAR(20) UNIQUE NOT NULL,
    Batch NVARCHAR(20),
    Semester NVARCHAR(20),
    Department NVARCHAR(100),
    AdmissionDate DATE
);

-- Create Courses Table
CREATE TABLE Courses (
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode NVARCHAR(20) UNIQUE NOT NULL,
    CourseName NVARCHAR(100) NOT NULL,
    Credit NVARCHAR(10),
    Department NVARCHAR(100),
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1
);

-- Create TeacherCourses Table (Many-to-Many relationship)
CREATE TABLE TeacherCourses (
    TeacherCourseID INT IDENTITY(1,1) PRIMARY KEY,
    TeacherID INT FOREIGN KEY REFERENCES Teachers(TeacherID),
    CourseID INT FOREIGN KEY REFERENCES Courses(CourseID),
    Semester NVARCHAR(20),
    Year NVARCHAR(10),
    IsActive BIT DEFAULT 1
);

-- Create StudentCourses Table (Many-to-Many relationship)
CREATE TABLE StudentCourses (
    StudentCourseID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    CourseID INT FOREIGN KEY REFERENCES Courses(CourseID),
    TeacherID INT FOREIGN KEY REFERENCES Teachers(TeacherID),
    Semester NVARCHAR(20),
    Year NVARCHAR(10),
    EnrollmentDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

-- Create Schedules Table
CREATE TABLE Schedules (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    TeacherID INT FOREIGN KEY REFERENCES Teachers(TeacherID),
    CourseID INT FOREIGN KEY REFERENCES Courses(CourseID),
    ScheduleDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Room NVARCHAR(50),
    ScheduleType NVARCHAR(20) DEFAULT 'Regular', -- Regular, Makeup
    Status NVARCHAR(20) DEFAULT 'Available', -- Available, Requested, Booked, Cancelled
    CreatedDate DATETIME DEFAULT GETDATE(),
    Notes NVARCHAR(500),
    RequestedBy INT NULL,
    AcceptedBy INT NULL
);

-- Create Notices Table
CREATE TABLE Notices (
    NoticeID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    PostedBy INT FOREIGN KEY REFERENCES Users(UserID),
    PostedDate DATETIME DEFAULT GETDATE(),
    ExpiryDate DATETIME,
    IsActive BIT DEFAULT 1,
    NoticeType NVARCHAR(20) DEFAULT 'General' -- General, Course, Department
);

-- Create NoticeRecipients Table (Many-to-Many relationship for notices)
CREATE TABLE NoticeRecipients (
    NoticeRecipientID INT IDENTITY(1,1) PRIMARY KEY,
    NoticeID INT FOREIGN KEY REFERENCES Notices(NoticeID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    IsRead BIT DEFAULT 0,
    ReadDate DATETIME
);

-- Create Attendance Table
CREATE TABLE Attendance (
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    ScheduleID INT FOREIGN KEY REFERENCES Schedules(ScheduleID),
    AttendanceDate DATE,
    Status NVARCHAR(20) DEFAULT 'Present', -- Present, Absent, Late
    Remarks NVARCHAR(200)
);
GO

-- Insert Sample Data

-- Insert Default Admin User (Active by default)
INSERT INTO Users (Username, Password, Email, FullName, UserType, Phone, Address, IsActive)
VALUES ('shoriful0404', '0404', 'shoriful@aiub.edu', 'Shoriful Admin', 'Admin', '01712345678', 'AIUB, Dhaka', 1);

-- Insert Sample Teachers
INSERT INTO Users (Username, Password, Email, FullName, UserType, Phone, Address, IsActive)
VALUES 
('teacher1', '123456', 'teacher1@aiub.edu', 'Dr. Ahmed Khan', 'Teacher', '01711111111', 'Dhaka', 1),
('teacher2', '123456', 'teacher2@aiub.edu', 'Prof. Sarah Johnson', 'Teacher', '01722222222', 'Dhaka', 1),
('teacher3', '123456', 'teacher3@aiub.edu', 'Dr. Mohammad Ali', 'Teacher', '01733333333', 'Dhaka', 1);

-- Insert Teachers details
INSERT INTO Teachers (UserID, Department, Qualification, Experience, Specialization)
SELECT UserID, 'Computer Science', 'PhD in Computer Science', '10 years', 'Database Systems'
FROM Users WHERE Username = 'teacher1';

INSERT INTO Teachers (UserID, Department, Qualification, Experience, Specialization)
SELECT UserID, 'Computer Science', 'PhD in Software Engineering', '8 years', 'Software Engineering'
FROM Users WHERE Username = 'teacher2';

INSERT INTO Teachers (UserID, Department, Qualification, Experience, Specialization)
SELECT UserID, 'Computer Science', 'PhD in AI', '12 years', 'Artificial Intelligence'
FROM Users WHERE Username = 'teacher3';

-- Insert Sample Students
INSERT INTO Users (Username, Password, Email, FullName, UserType, Phone, Address, IsActive)
VALUES 
('student1', '123456', 'student1@aiub.edu', 'Rahim Ahmed', 'Student', '01811111111', 'Dhaka', 1),
('student2', '123456', 'student2@aiub.edu', 'Fatima Khan', 'Student', '01822222222', 'Dhaka', 1),
('student3', '123456', 'student3@aiub.edu', 'Karim Hassan', 'Student', '01833333333', 'Dhaka', 1),
('student4', '123456', 'student4@aiub.edu', 'Aisha Rahman', 'Student', '01844444444', 'Dhaka', 1),
('student5', '123456', 'student5@aiub.edu', 'Imran Ali', 'Student', '01855555555', 'Dhaka', 1);

-- Insert Students details
INSERT INTO Students (UserID, StudentID_Number, Batch, Semester, Department, AdmissionDate)
SELECT UserID, '2021-1-60-001', '2021', '8th', 'Computer Science', '2021-01-15'
FROM Users WHERE Username = 'student1';

INSERT INTO Students (UserID, StudentID_Number, Batch, Semester, Department, AdmissionDate)
SELECT UserID, '2021-1-60-002', '2021', '8th', 'Computer Science', '2021-01-15'
FROM Users WHERE Username = 'student2';

INSERT INTO Students (UserID, StudentID_Number, Batch, Semester, Department, AdmissionDate)
SELECT UserID, '2021-1-60-003', '2021', '8th', 'Computer Science', '2021-01-15'
FROM Users WHERE Username = 'student3';

INSERT INTO Students (UserID, StudentID_Number, Batch, Semester, Department, AdmissionDate)
SELECT UserID, '2021-1-60-004', '2021', '8th', 'Computer Science', '2021-01-15'
FROM Users WHERE Username = 'student4';

INSERT INTO Students (UserID, StudentID_Number, Batch, Semester, Department, AdmissionDate)
SELECT UserID, '2021-1-60-005', '2021', '8th', 'Computer Science', '2021-01-15'
FROM Users WHERE Username = 'student5';

-- Insert Sample Courses
INSERT INTO Courses (CourseCode, CourseName, Credit, Department, Description)
VALUES 
('CSE470', 'Database Management Systems', '3.0', 'Computer Science', 'Advanced database concepts and SQL programming'),
('CSE471', 'Software Engineering', '3.0', 'Computer Science', 'Software development methodologies and practices'),
('CSE472', 'Artificial Intelligence', '3.0', 'Computer Science', 'AI algorithms and machine learning concepts'),
('CSE473', 'Web Technologies', '3.0', 'Computer Science', 'Modern web development technologies'),
('CSE474', 'Computer Networks', '3.0', 'Computer Science', 'Network protocols and architecture'),
('CSE475', 'Operating Systems', '3.0', 'Computer Science', 'OS concepts and system programming'),
('CSE476', 'Data Structures', '3.0', 'Computer Science', 'Advanced data structures and algorithms');

-- Insert Teacher-Course Assignments
INSERT INTO TeacherCourses (TeacherID, CourseID, Semester, Year)
SELECT t.TeacherID, c.CourseID, '8th', '2024'
FROM Teachers t, Courses c
WHERE t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher1')
AND c.CourseCode = 'CSE470';

INSERT INTO TeacherCourses (TeacherID, CourseID, Semester, Year)
SELECT t.TeacherID, c.CourseID, '8th', '2024'
FROM Teachers t, Courses c
WHERE t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher2')
AND c.CourseCode = 'CSE471';

INSERT INTO TeacherCourses (TeacherID, CourseID, Semester, Year)
SELECT t.TeacherID, c.CourseID, '8th', '2024'
FROM Teachers t, Courses c
WHERE t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher3')
AND c.CourseCode = 'CSE472';

-- Insert Student-Course Enrollments
INSERT INTO StudentCourses (StudentID, CourseID, TeacherID, Semester, Year)
SELECT s.StudentID, c.CourseID, t.TeacherID, '8th', '2024'
FROM Students s, Courses c, Teachers t
WHERE s.UserID = (SELECT UserID FROM Users WHERE Username = 'student1')
AND c.CourseCode = 'CSE470'
AND t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher1');

INSERT INTO StudentCourses (StudentID, CourseID, TeacherID, Semester, Year)
SELECT s.StudentID, c.CourseID, t.TeacherID, '8th', '2024'
FROM Students s, Courses c, Teachers t
WHERE s.UserID = (SELECT UserID FROM Users WHERE Username = 'student2')
AND c.CourseCode = 'CSE471'
AND t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher2');

INSERT INTO StudentCourses (StudentID, CourseID, TeacherID, Semester, Year)
SELECT s.StudentID, c.CourseID, t.TeacherID, '8th', '2024'
FROM Students s, Courses c, Teachers t
WHERE s.UserID = (SELECT UserID FROM Users WHERE Username = 'student3')
AND c.CourseCode = 'CSE472'
AND t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher3');

-- Insert Sample Schedules
INSERT INTO Schedules (TeacherID, CourseID, ScheduleDate, StartTime, EndTime, Room, ScheduleType, Status)
SELECT t.TeacherID, c.CourseID, '2024-12-20', '10:00:00', '11:30:00', 'Room 501', 'Regular', 'Scheduled'
FROM Teachers t, Courses c
WHERE t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher1')
AND c.CourseCode = 'CSE470';

INSERT INTO Schedules (TeacherID, CourseID, ScheduleDate, StartTime, EndTime, Room, ScheduleType, Status)
SELECT t.TeacherID, c.CourseID, '2024-12-21', '14:00:00', '15:30:00', 'Room 502', 'Makeup', 'Scheduled'
FROM Teachers t, Courses c
WHERE t.UserID = (SELECT UserID FROM Users WHERE Username = 'teacher2')
AND c.CourseCode = 'CSE471';

-- Insert Sample Notices
INSERT INTO Notices (Title, Content, PostedBy, NoticeType)
SELECT 'Welcome to New Semester', 'Welcome all students to the new semester. Please check your course schedules.', UserID, 'General'
FROM Users WHERE Username = 'shoriful0404';

INSERT INTO Notices (Title, Content, PostedBy, NoticeType)
SELECT 'Database Class Cancelled', 'Database Management Systems class on Friday is cancelled due to teacher illness.', UserID, 'Course'
FROM Users WHERE Username = 'teacher1';

INSERT INTO Notices (Title, Content, PostedBy, NoticeType)
SELECT 'Makeup Class Schedule', 'Makeup classes will be held next week. Please check the schedule.', UserID, 'General'
FROM Users WHERE Username = 'shoriful0404';

-- Create Views for easier data access

-- View for Teacher Dashboard
CREATE VIEW TeacherDashboardView AS
SELECT 
    t.TeacherID,
    u.FullName AS TeacherName,
    c.CourseCode,
    c.CourseName,
    tc.Semester,
    tc.Year,
    COUNT(sc.StudentID) AS EnrolledStudents
FROM Teachers t
JOIN Users u ON t.UserID = u.UserID
JOIN TeacherCourses tc ON t.TeacherID = tc.TeacherID
JOIN Courses c ON tc.CourseID = c.CourseID
LEFT JOIN StudentCourses sc ON c.CourseID = sc.CourseID AND t.TeacherID = sc.TeacherID
WHERE tc.IsActive = 1
GROUP BY t.TeacherID, u.FullName, c.CourseCode, c.CourseName, tc.Semester, tc.Year;
GO

-- View for Student Dashboard
CREATE VIEW StudentDashboardView AS
SELECT 
    s.StudentID,
    u.FullName AS StudentName,
    s.StudentID_Number,
    c.CourseCode,
    c.CourseName,
    tu.FullName AS TeacherName,
    sc.Semester,
    sc.Year
FROM Students s
JOIN Users u ON s.UserID = u.UserID
JOIN StudentCourses sc ON s.StudentID = sc.StudentID
JOIN Courses c ON sc.CourseID = c.CourseID
JOIN Teachers t ON sc.TeacherID = t.TeacherID
JOIN Users tu ON t.UserID = tu.UserID
WHERE sc.IsActive = 1;
GO

-- View for Admin Dashboard
CREATE VIEW AdminDashboardView AS
SELECT 
    UserType,
    COUNT(*) AS UserCount
FROM Users
WHERE IsActive = 1
GROUP BY UserType;
GO

-- Create Stored Procedures

-- Procedure to get user login
CREATE PROCEDURE sp_UserLogin
    @Username NVARCHAR(50),
    @Password NVARCHAR(255)
AS
BEGIN
    SELECT 
        u.UserID, 
        u.Username, 
        u.Email, 
        u.FullName, 
        u.UserType, 
        u.IsActive,
        t.TeacherID,
        s.StudentID
    FROM Users u
    LEFT JOIN Teachers t ON u.UserID = t.UserID
    LEFT JOIN Students s ON u.UserID = s.UserID
    WHERE u.Username = @Username AND u.Password = @Password;
END;
GO

-- Procedure to get teacher courses
CREATE PROCEDURE sp_GetTeacherCourses
    @TeacherID INT
AS
BEGIN
    SELECT 
        c.CourseID,
        c.CourseCode,
        c.CourseName,
        c.Credit,
        tc.Semester,
        tc.Year,
        COUNT(sc.StudentID) AS EnrolledStudents
    FROM TeacherCourses tc
    JOIN Courses c ON tc.CourseID = c.CourseID
    LEFT JOIN StudentCourses sc ON c.CourseID = sc.CourseID AND tc.TeacherID = sc.TeacherID
    WHERE tc.TeacherID = @TeacherID AND tc.IsActive = 1
    GROUP BY c.CourseID, c.CourseCode, c.CourseName, c.Credit, tc.Semester, tc.Year;
END;
GO

-- Procedure to get student courses
CREATE PROCEDURE sp_GetStudentCourses
    @StudentID INT
AS
BEGIN
    SELECT 
        c.CourseID,
        c.CourseCode,
        c.CourseName,
        c.Credit,
        tu.FullName AS TeacherName,
        sc.Semester,
        sc.Year
    FROM StudentCourses sc
    JOIN Courses c ON sc.CourseID = c.CourseID
    JOIN Teachers t ON sc.TeacherID = t.TeacherID
    JOIN Users tu ON t.UserID = tu.UserID
    WHERE sc.StudentID = @StudentID AND sc.IsActive = 1;
END;
GO

-- Procedure to get schedules
CREATE PROCEDURE sp_GetSchedules
    @TeacherID INT = NULL,
    @CourseID INT = NULL,
    @DateFrom DATE = NULL,
    @DateTo DATE = NULL
AS
BEGIN
    SELECT 
        s.ScheduleID,
        s.ScheduleDate,
        s.StartTime,
        s.EndTime,
        s.Room,
        s.ScheduleType,
        s.Status,
        c.CourseCode,
        c.CourseName,
        tu.FullName AS TeacherName
    FROM Schedules s
    JOIN Courses c ON s.CourseID = c.CourseID
    JOIN Teachers t ON s.TeacherID = t.TeacherID
    JOIN Users tu ON t.UserID = tu.UserID
    WHERE (@TeacherID IS NULL OR s.TeacherID = @TeacherID)
        AND (@CourseID IS NULL OR s.CourseID = @CourseID)
        AND (@DateFrom IS NULL OR s.ScheduleDate >= @DateFrom)
        AND (@DateTo IS NULL OR s.ScheduleDate <= @DateTo)
    ORDER BY s.ScheduleDate, s.StartTime;
END;
GO

-- Procedure to get notices
CREATE PROCEDURE sp_GetNotices
    @UserID INT = NULL,
    @NoticeType NVARCHAR(20) = NULL
AS
BEGIN
    SELECT 
        n.NoticeID,
        n.Title,
        n.Content,
        n.PostedDate,
        n.ExpiryDate,
        n.NoticeType,
        u.FullName AS PostedBy,
        CASE WHEN nr.IsRead = 1 THEN 'Read' ELSE 'Unread' END AS ReadStatus
    FROM Notices n
    JOIN Users u ON n.PostedBy = u.UserID
    LEFT JOIN NoticeRecipients nr ON n.NoticeID = nr.NoticeID AND nr.UserID = @UserID
    WHERE n.IsActive = 1
        AND (@NoticeType IS NULL OR n.NoticeType = @NoticeType)
        AND (n.ExpiryDate IS NULL OR n.ExpiryDate >= GETDATE())
    ORDER BY n.PostedDate DESC;
END;
GO

-- Procedure to get all users for admin
CREATE PROCEDURE sp_GetAllUsers
AS
BEGIN
    SELECT 
        u.UserID,
        u.Username,
        u.FullName,
        u.Email,
        u.UserType,
        u.Phone,
        u.Address,
        u.CreatedDate,
        u.IsActive,
        CASE 
            WHEN u.UserType = 'Teacher' THEN t.Department
            WHEN u.UserType = 'Student' THEN s.Department
            ELSE NULL
        END AS Department
    FROM Users u
    LEFT JOIN Teachers t ON u.UserID = t.UserID
    LEFT JOIN Students s ON u.UserID = s.UserID
    ORDER BY u.CreatedDate DESC;
END;
GO

-- Procedure to get pending users
CREATE PROCEDURE sp_GetPendingUsers
AS
BEGIN
    SELECT 
        UserID,
        Username,
        FullName,
        Email,
        UserType,
        Phone,
        Address,
        CreatedDate
    FROM Users
    WHERE IsActive = 0
    ORDER BY CreatedDate DESC;
END;
GO

