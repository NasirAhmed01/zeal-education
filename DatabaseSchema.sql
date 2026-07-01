-- Zeal Education Manager Database Schema
-- SQL Server Express Compatible

USE master;
GO

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ZealEducationDB')
BEGIN
    CREATE DATABASE ZealEducationDB;
END
GO

USE ZealEducationDB;
GO

-- 1. Users Table (for authentication)
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Faculty', 'Student')),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL
);

-- 2. Courses Table
CREATE TABLE Courses (
    CourseId INT PRIMARY KEY IDENTITY(1,1),
    CourseCode NVARCHAR(20) NOT NULL UNIQUE,
    CourseName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    DurationMonths INT NOT NULL,
    CourseFees DECIMAL(10,2) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE()
);

-- 3. Faculty Table
CREATE TABLE Faculty (
    FacultyId INT PRIMARY KEY IDENTITY(1,1),
    FacultyCode NVARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    DateOfBirth DATE,
    DateOfJoining DATE NOT NULL,
    Qualification NVARCHAR(200),
    Specialization NVARCHAR(200),
    Address NVARCHAR(500),
    City NVARCHAR(50),
    State NVARCHAR(50),
    PinCode NVARCHAR(10),
    Salary DECIMAL(10,2),
    UserId INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- 4. Batches Table
CREATE TABLE Batches (
    BatchId INT PRIMARY KEY IDENTITY(1,1),
    BatchCode NVARCHAR(20) NOT NULL UNIQUE,
    BatchName NVARCHAR(100) NOT NULL,
    CourseId INT NOT NULL,
    FacultyId INT,
    StartDate DATE NOT NULL,
    EndDate DATE,
    BatchTiming NVARCHAR(50), -- e.g., "10:00 AM - 12:00 PM"
    MaxStudents INT DEFAULT 30,
    CurrentStrength INT DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active' CHECK (Status IN ('Active', 'Completed', 'Upcoming')),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (FacultyId) REFERENCES Faculty(FacultyId)
);

-- 5. Candidates/Students Table
CREATE TABLE Candidates (
    CandidateId INT PRIMARY KEY IDENTITY(1,1),
    RegistrationNo NVARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    DateOfBirth DATE,
    Gender NVARCHAR(10) CHECK (Gender IN ('Male', 'Female', 'Other')),
    Address NVARCHAR(500),
    City NVARCHAR(50),
    State NVARCHAR(50),
    PinCode NVARCHAR(10),
    Qualification NVARCHAR(100),
    BatchId INT,
    DateOfJoining DATE NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Active' CHECK (Status IN ('Active', 'Break', 'Completed', 'Discontinued')),
    UserId INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- 6. Fee Payments Table
CREATE TABLE FeePayments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    CandidateId INT NOT NULL,
    TotalFees DECIMAL(10,2) NOT NULL,
    AmountPaid DECIMAL(10,2) NOT NULL,
    BalanceAmount DECIMAL(10,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    PaymentMode NVARCHAR(20) CHECK (PaymentMode IN ('Cash', 'Card', 'UPI', 'NetBanking', 'Cheque')),
    TransactionId NVARCHAR(100),
    Discount DECIMAL(10,2) DEFAULT 0,
    Remarks NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(CandidateId)
);

-- 7. Fines Table
CREATE TABLE Fines (
    FineId INT PRIMARY KEY IDENTITY(1,1),
    CandidateId INT NOT NULL,
    FineAmount DECIMAL(10,2) NOT NULL,
    Reason NVARCHAR(500) NOT NULL,
    FineDate DATE NOT NULL,
    IsPaid BIT DEFAULT 0,
    PaymentDate DATE NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(CandidateId)
);

-- 8. Exams Table
CREATE TABLE Exams (
    ExamId INT PRIMARY KEY IDENTITY(1,1),
    ExamName NVARCHAR(100) NOT NULL,
    CourseId INT NOT NULL,
    BatchId INT NOT NULL,
    ExamDate DATE NOT NULL,
    ExamTime NVARCHAR(20),
    Duration INT NOT NULL, -- in minutes
    TotalMarks INT NOT NULL,
    PassingMarks INT NOT NULL,
    ExamType NVARCHAR(20) CHECK (ExamType IN ('Theory', 'Practical', 'Viva', 'Assignment')),
    Status NVARCHAR(20) DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'Ongoing', 'Completed', 'Cancelled')),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId)
);

-- 9. Exam Results Table
CREATE TABLE ExamResults (
    ResultId INT PRIMARY KEY IDENTITY(1,1),
    ExamId INT NOT NULL,
    CandidateId INT NOT NULL,
    MarksObtained DECIMAL(5,2) NOT NULL,
    Grade NVARCHAR(5),
    Status NVARCHAR(20) CHECK (Status IN ('Pass', 'Fail', 'Absent')),
    Remarks NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ExamId) REFERENCES Exams(ExamId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(CandidateId)
);

-- 10. Enquiries Table
CREATE TABLE Enquiries (
    EnquiryId INT PRIMARY KEY IDENTITY(1,1),
    EnquiryNo NVARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20) NOT NULL,
    CourseId INT,
    Source NVARCHAR(50), -- Walk-in, Phone, Website, Reference
    Status NVARCHAR(20) DEFAULT 'New' CHECK (Status IN ('New', 'Contacted', 'FollowUp', 'Enrolled', 'Lost')),
    EnquiryDate DATE NOT NULL,
    FollowUpDate DATE,
    AssignedTo INT, -- Faculty/Admin who handles this
    Remarks NVARCHAR(1000),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (AssignedTo) REFERENCES Users(UserId)
);

-- 11. Attendance Table
CREATE TABLE Attendance (
    AttendanceId INT PRIMARY KEY IDENTITY(1,1),
    CandidateId INT NOT NULL,
    BatchId INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    Status NVARCHAR(10) CHECK (Status IN ('Present', 'Absent', 'Late', 'Leave')),
    Remarks NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(CandidateId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId)
);

-- 12. Study Materials Table
CREATE TABLE StudyMaterials (
    MaterialId INT PRIMARY KEY IDENTITY(1,1),
    MaterialName NVARCHAR(200) NOT NULL,
    CourseId INT NOT NULL,
    MaterialType NVARCHAR(50), -- PDF, Video, Document
    FilePath NVARCHAR(500),
    Description NVARCHAR(1000),
    UploadedBy INT,
    UploadedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (UploadedBy) REFERENCES Users(UserId)
);

-- 13. Certificates Table
CREATE TABLE Certificates (
    CertificateId INT PRIMARY KEY IDENTITY(1,1),
    CertificateNo NVARCHAR(20) NOT NULL UNIQUE,
    CandidateId INT NOT NULL,
    CourseId INT NOT NULL,
    IssueDate DATE NOT NULL,
    Grade NVARCHAR(10),
    Status NVARCHAR(20) DEFAULT 'Issued' CHECK (Status IN ('Issued', 'Applied', 'Processing')),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(CandidateId),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)
);

-- 14. Faculty Batch Assignment (Many-to-Many)
CREATE TABLE FacultyBatchAssignments (
    AssignmentId INT PRIMARY KEY IDENTITY(1,1),
    FacultyId INT NOT NULL,
    BatchId INT NOT NULL,
    AssignedDate DATE DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (FacultyId) REFERENCES Faculty(FacultyId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId)
);

-- Create Indexes for better performance
CREATE INDEX IX_Candidates_BatchId ON Candidates(BatchId);
CREATE INDEX IX_Candidates_RegistrationNo ON Candidates(RegistrationNo);
CREATE INDEX IX_FeePayments_CandidateId ON FeePayments(CandidateId);
CREATE INDEX IX_ExamResults_ExamId ON ExamResults(ExamId);
CREATE INDEX IX_ExamResults_CandidateId ON ExamResults(CandidateId);
CREATE INDEX IX_Enquiries_Status ON Enquiries(Status);
CREATE INDEX IX_Enquiries_EnquiryDate ON Enquiries(EnquiryDate);
CREATE INDEX IX_Attendance_Date ON Attendance(AttendanceDate);
CREATE INDEX IX_Batches_Status ON Batches(Status);

GO

-- Insert Sample Data

-- Insert Admin User
-- IMPORTANT: Password needs to be set via the application!
-- For initial setup, use the Register page to create admin account
-- Then update the Role to 'Admin' using SQL
-- 
-- Alternatively, this creates a temporary user with password: "password" (simple)
-- Login, then change your password through the app
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedDate) VALUES 
('admin', 'admin@zeal.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'Admin', 1, GETDATE());
-- Password is: password
-- 
-- TO SET YOUR OWN PASSWORD:
-- 1. Run the app and go to Register page
-- 2. Register with your desired email/password
-- 3. Run: UPDATE Users SET Role='Admin' WHERE Email='your@email.com'

-- Insert Sample Courses
INSERT INTO Courses (CourseCode, CourseName, Description, DurationMonths, CourseFees) VALUES
('CS101', 'C# Programming', 'Complete C# programming from basics to advanced', 3, 15000.00),
('WD101', 'Web Development', 'Full Stack Web Development with ASP.NET', 6, 30000.00),
('PY101', 'Python Programming', 'Python programming for beginners', 3, 12000.00),
('DS101', 'Data Science', 'Introduction to Data Science and Machine Learning', 6, 35000.00),
('JV101', 'Java Programming', 'Core Java and Advanced Java', 4, 18000.00);

-- Insert Sample Faculty
INSERT INTO Faculty (FacultyCode, FirstName, LastName, Email, Phone, DateOfBirth, DateOfJoining, Qualification, Specialization, Salary) VALUES
('FAC001', 'Rajesh', 'Kumar', 'rajesh.kumar@zeal.com', '9876543210', '1985-05-15', '2020-01-15', 'M.Tech', 'Computer Science', 45000.00),
('FAC002', 'Priya', 'Sharma', 'priya.sharma@zeal.com', '9876543211', '1990-08-20', '2021-03-10', 'MCA', 'Software Development', 40000.00),
('FAC003', 'Amit', 'Patel', 'amit.patel@zeal.com', '9876543212', '1988-12-05', '2019-07-01', 'M.Sc', 'Data Science', 42000.00);

-- Insert Sample Batches
INSERT INTO Batches (BatchCode, BatchName, CourseId, FacultyId, StartDate, EndDate, BatchTiming, MaxStudents, Status) VALUES
('B2024-CS01', 'C# Morning Batch Jan 2024', 1, 1, '2024-01-15', '2024-04-15', '10:00 AM - 12:00 PM', 30, 'Active'),
('B2024-WD01', 'Web Dev Evening Batch', 2, 2, '2024-02-01', '2024-08-01', '06:00 PM - 08:00 PM', 25, 'Active'),
('B2024-PY01', 'Python Weekend Batch', 3, 3, '2024-03-01', '2024-06-01', '09:00 AM - 01:00 PM', 20, 'Upcoming');

-- Insert Sample Students
INSERT INTO Candidates (RegistrationNo, FirstName, LastName, Email, Phone, DateOfBirth, Gender, Address, City, State, BatchId, DateOfJoining, Status) VALUES
('REG2024001', 'Aarav', 'Singh', 'aarav.singh@email.com', '9123456789', '2000-06-15', 'Male', '123 Park Street', 'Mumbai', 'Maharashtra', 1, '2024-01-15', 'Active'),
('REG2024002', 'Diya', 'Verma', 'diya.verma@email.com', '9123456790', '1999-09-20', 'Female', '456 Lake View', 'Delhi', 'Delhi', 1, '2024-01-15', 'Active'),
('REG2024003', 'Rohan', 'Mehta', 'rohan.mehta@email.com', '9123456791', '2001-03-10', 'Male', '789 Garden Road', 'Pune', 'Maharashtra', 2, '2024-02-01', 'Active');

-- Insert Sample Enquiries
INSERT INTO Enquiries (EnquiryNo, FirstName, LastName, Email, Phone, CourseId, Source, Status, EnquiryDate, Remarks) VALUES
('ENQ2024001', 'Vikram', 'Shah', 'vikram.shah@email.com', '9234567890', 1, 'Walk-in', 'New', '2024-01-28', 'Interested in C# course'),
('ENQ2024002', 'Neha', 'Reddy', 'neha.reddy@email.com', '9234567891', 4, 'Website', 'Contacted', '2024-01-27', 'Wants to know about Data Science'),
('ENQ2024003', 'Karan', 'Joshi', 'karan.joshi@email.com', '9234567892', 2, 'Reference', 'FollowUp', '2024-01-25', 'Friend studying in batch B2024-WD01');

GO

PRINT 'Database schema created successfully!';
PRINT 'Sample data inserted successfully!';
