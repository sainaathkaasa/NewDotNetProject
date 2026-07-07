namespace NewDotNetRandomProject.Data;

public static class DatabaseScripts
{
    public static readonly string[] AllBatches =
    [
        """
        IF OBJECT_ID(N'dbo.StudentMarks', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.StudentMarks
            (
                MarkId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudentMarks PRIMARY KEY,
                StudentId INT NOT NULL,
                SubjectId INT NOT NULL,
                AcademicYear TINYINT NOT NULL,
                InternalMarks DECIMAL(5,2) NOT NULL,
                ExternalMarks DECIMAL(5,2) NOT NULL,
                UpdatedByTeacherId INT NOT NULL,
                UpdatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_StudentMarks_UpdatedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT CK_StudentMarks_AcademicYear CHECK (AcademicYear BETWEEN 1 AND 4),
                CONSTRAINT CK_StudentMarks_Internal CHECK (InternalMarks BETWEEN 0 AND 50),
                CONSTRAINT CK_StudentMarks_External CHECK (ExternalMarks BETWEEN 0 AND 50)
            );
        END

        IF OBJECT_ID(N'dbo.TeacherSubjects', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.TeacherSubjects
            (
                TeacherId INT NOT NULL,
                SubjectId INT NOT NULL,
                AssignedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_TeacherSubjects_AssignedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT PK_TeacherSubjects PRIMARY KEY (TeacherId, SubjectId)
            );
        END

        IF OBJECT_ID(N'dbo.Subjects', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Subjects
            (
                SubjectId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subjects PRIMARY KEY,
                SubjectCode NVARCHAR(30) NOT NULL,
                SubjectName NVARCHAR(160) NOT NULL,
                AcademicYear TINYINT NOT NULL,
                Department NVARCHAR(80) NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_Subjects_IsActive DEFAULT 1,
                CONSTRAINT UQ_Subjects_SubjectCode UNIQUE (SubjectCode),
                CONSTRAINT CK_Subjects_AcademicYear CHECK (AcademicYear BETWEEN 1 AND 4)
            );
        END

        IF OBJECT_ID(N'dbo.Teachers', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Teachers
            (
                TeacherId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Teachers PRIMARY KEY,
                UserId INT NOT NULL,
                EmployeeCode NVARCHAR(30) NOT NULL,
                FullName NVARCHAR(160) NOT NULL,
                Department NVARCHAR(80) NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_Teachers_IsActive DEFAULT 1,
                CONSTRAINT UQ_Teachers_UserId UNIQUE (UserId),
                CONSTRAINT UQ_Teachers_EmployeeCode UNIQUE (EmployeeCode)
            );
        END

        IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Students
            (
                StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
                UserId INT NOT NULL,
                RollNumber NVARCHAR(30) NOT NULL,
                AdmissionNumber NVARCHAR(30) NOT NULL,
                FullName NVARCHAR(160) NOT NULL,
                Email NVARCHAR(160) NOT NULL,
                PhoneNumber NVARCHAR(20) NULL,
                Department NVARCHAR(80) NOT NULL,
                CurrentYear TINYINT NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT 1,
                CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Students_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT UQ_Students_UserId UNIQUE (UserId),
                CONSTRAINT UQ_Students_RollNumber UNIQUE (RollNumber),
                CONSTRAINT UQ_Students_AdmissionNumber UNIQUE (AdmissionNumber),
                CONSTRAINT CK_Students_CurrentYear CHECK (CurrentYear BETWEEN 1 AND 4)
            );
        END

        IF OBJECT_ID(N'dbo.ApplicationUsers', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.ApplicationUsers
            (
                UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ApplicationUsers PRIMARY KEY,
                UserName NVARCHAR(80) NOT NULL,
                PasswordSalt NVARCHAR(80) NOT NULL,
                PasswordHash NVARCHAR(128) NOT NULL,
                FullName NVARCHAR(160) NOT NULL,
                RoleName NVARCHAR(30) NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_ApplicationUsers_IsActive DEFAULT 1,
                CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_ApplicationUsers_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT UQ_ApplicationUsers_UserName UNIQUE (UserName),
                CONSTRAINT CK_ApplicationUsers_RoleName CHECK (RoleName IN ('Admin', 'Teacher', 'Student'))
            );
        END
        """,

        """
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Students_ApplicationUsers')
            ALTER TABLE dbo.Students ADD CONSTRAINT FK_Students_ApplicationUsers FOREIGN KEY (UserId) REFERENCES dbo.ApplicationUsers(UserId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Teachers_ApplicationUsers')
            ALTER TABLE dbo.Teachers ADD CONSTRAINT FK_Teachers_ApplicationUsers FOREIGN KEY (UserId) REFERENCES dbo.ApplicationUsers(UserId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_TeacherSubjects_Teachers')
            ALTER TABLE dbo.TeacherSubjects ADD CONSTRAINT FK_TeacherSubjects_Teachers FOREIGN KEY (TeacherId) REFERENCES dbo.Teachers(TeacherId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_TeacherSubjects_Subjects')
            ALTER TABLE dbo.TeacherSubjects ADD CONSTRAINT FK_TeacherSubjects_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentMarks_Students')
            ALTER TABLE dbo.StudentMarks ADD CONSTRAINT FK_StudentMarks_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentMarks_Subjects')
            ALTER TABLE dbo.StudentMarks ADD CONSTRAINT FK_StudentMarks_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentMarks_Teachers')
            ALTER TABLE dbo.StudentMarks ADD CONSTRAINT FK_StudentMarks_Teachers FOREIGN KEY (UpdatedByTeacherId) REFERENCES dbo.Teachers(TeacherId);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_StudentMarks_Student_Subject' AND object_id = OBJECT_ID(N'dbo.StudentMarks'))
            CREATE UNIQUE INDEX UX_StudentMarks_Student_Subject ON dbo.StudentMarks(StudentId, SubjectId);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StudentMarks_Student_Year' AND object_id = OBJECT_ID(N'dbo.StudentMarks'))
            CREATE INDEX IX_StudentMarks_Student_Year ON dbo.StudentMarks(StudentId, AcademicYear) INCLUDE(SubjectId, InternalMarks, ExternalMarks);
        """,

        """
        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'admin')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'admin', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltadmin@123'), 2), N'System Administrator', N'Admin');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'teacher.cse')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'teacher.cse', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltteacher@123'), 2), N'CSE Faculty', N'Teacher');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Teachers WHERE EmployeeCode = N'TCH-CSE-001')
        BEGIN
            INSERT INTO dbo.Teachers (UserId, EmployeeCode, FullName, Department)
            SELECT UserId, N'TCH-CSE-001', N'CSE Faculty', N'CSE'
            FROM dbo.ApplicationUsers
            WHERE UserName = N'teacher.cse';
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Subjects)
        BEGIN
            INSERT INTO dbo.Subjects (SubjectCode, SubjectName, AcademicYear, Department)
            VALUES
                (N'CSE101', N'Programming Fundamentals', 1, N'CSE'),
                (N'CSE201', N'Data Structures', 2, N'CSE'),
                (N'CSE301', N'Database Management Systems', 3, N'CSE'),
                (N'CSE401', N'Cloud Computing', 4, N'CSE');
        END

        INSERT INTO dbo.TeacherSubjects (TeacherId, SubjectId)
        SELECT t.TeacherId, s.SubjectId
        FROM dbo.Teachers t
        CROSS JOIN dbo.Subjects s
        WHERE t.EmployeeCode = N'TCH-CSE-001'
          AND s.Department = N'CSE'
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.TeacherSubjects ts
              WHERE ts.TeacherId = t.TeacherId
                AND ts.SubjectId = s.SubjectId
          );

        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'student.first')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'student.first', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltstudent@123'), 2), N'Arjun Reddy', N'Student');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'student.second')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'student.second', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltstudent@123'), 2), N'Priya Sharma', N'Student');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'student.third')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'student.third', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltstudent@123'), 2), N'Kiran Kumar', N'Student');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = N'student.fourth')
        BEGIN
            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (N'student.fourth', N'student-management-demo-salt', CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', N'student-management-demo-saltstudent@123'), 2), N'Neha Verma', N'Student');
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE RollNumber = N'CSE-2026-001')
        BEGIN
            INSERT INTO dbo.Students (UserId, RollNumber, AdmissionNumber, FullName, Email, PhoneNumber, Department, CurrentYear)
            SELECT UserId, N'CSE-2026-001', N'ADM-2026-001', N'Arjun Reddy', N'arjun.reddy@example.com', N'9876543210', N'CSE', 1
            FROM dbo.ApplicationUsers
            WHERE UserName = N'student.first';
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE RollNumber = N'CSE-2025-014')
        BEGIN
            INSERT INTO dbo.Students (UserId, RollNumber, AdmissionNumber, FullName, Email, PhoneNumber, Department, CurrentYear)
            SELECT UserId, N'CSE-2025-014', N'ADM-2025-014', N'Priya Sharma', N'priya.sharma@example.com', N'9876543211', N'CSE', 2
            FROM dbo.ApplicationUsers
            WHERE UserName = N'student.second';
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE RollNumber = N'CSE-2024-021')
        BEGIN
            INSERT INTO dbo.Students (UserId, RollNumber, AdmissionNumber, FullName, Email, PhoneNumber, Department, CurrentYear)
            SELECT UserId, N'CSE-2024-021', N'ADM-2024-021', N'Kiran Kumar', N'kiran.kumar@example.com', N'9876543212', N'CSE', 3
            FROM dbo.ApplicationUsers
            WHERE UserName = N'student.third';
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE RollNumber = N'CSE-2023-009')
        BEGIN
            INSERT INTO dbo.Students (UserId, RollNumber, AdmissionNumber, FullName, Email, PhoneNumber, Department, CurrentYear)
            SELECT UserId, N'CSE-2023-009', N'ADM-2023-009', N'Neha Verma', N'neha.verma@example.com', N'9876543213', N'CSE', 4
            FROM dbo.ApplicationUsers
            WHERE UserName = N'student.fourth';
        END

        INSERT INTO dbo.StudentMarks (StudentId, SubjectId, AcademicYear, InternalMarks, ExternalMarks, UpdatedByTeacherId)
        SELECT st.StudentId, sub.SubjectId, sub.AcademicYear, seed.InternalMarks, seed.ExternalMarks, t.TeacherId
        FROM
        (
            VALUES
                (N'CSE-2026-001', N'CSE101', CONVERT(DECIMAL(5,2), 42), CONVERT(DECIMAL(5,2), 44)),
                (N'CSE-2025-014', N'CSE201', CONVERT(DECIMAL(5,2), 39), CONVERT(DECIMAL(5,2), 46)),
                (N'CSE-2024-021', N'CSE301', CONVERT(DECIMAL(5,2), 45), CONVERT(DECIMAL(5,2), 43)),
                (N'CSE-2023-009', N'CSE401', CONVERT(DECIMAL(5,2), 41), CONVERT(DECIMAL(5,2), 47))
        ) seed(RollNumber, SubjectCode, InternalMarks, ExternalMarks)
        INNER JOIN dbo.Students st ON st.RollNumber = seed.RollNumber
        INNER JOIN dbo.Subjects sub ON sub.SubjectCode = seed.SubjectCode
        INNER JOIN dbo.Teachers t ON t.EmployeeCode = N'TCH-CSE-001'
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.StudentMarks existing
            WHERE existing.StudentId = st.StudentId
              AND existing.SubjectId = sub.SubjectId
        );
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_AuthenticateUser
            @UserName NVARCHAR(80)
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                u.UserId,
                u.UserName,
                u.PasswordSalt,
                u.PasswordHash,
                u.FullName,
                u.RoleName,
                s.StudentId,
                s.CurrentYear,
                t.TeacherId
            FROM dbo.ApplicationUsers u
            LEFT JOIN dbo.Students s ON s.UserId = u.UserId AND s.IsActive = 1
            LEFT JOIN dbo.Teachers t ON t.UserId = u.UserId AND t.IsActive = 1
            WHERE u.UserName = @UserName
              AND u.IsActive = 1;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_RegisterStudent
            @FullName NVARCHAR(160),
            @Email NVARCHAR(160),
            @PhoneNumber NVARCHAR(20) = NULL,
            @Department NVARCHAR(80),
            @CurrentYear TINYINT,
            @RollNumber NVARCHAR(30),
            @AdmissionNumber NVARCHAR(30),
            @UserName NVARCHAR(80),
            @PasswordSalt NVARCHAR(80),
            @PasswordHash NVARCHAR(128)
        AS
        BEGIN
            SET NOCOUNT ON;
            SET XACT_ABORT ON;

            IF @CurrentYear NOT BETWEEN 1 AND 4
                THROW 51000, 'Current year must be between first and fourth year.', 1;

            IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentCode = @Department AND IsActive = 1)
                THROW 51003, 'Department does not exist or is inactive.', 1;

            IF EXISTS (SELECT 1 FROM dbo.ApplicationUsers WHERE UserName = @UserName)
                THROW 51001, 'Username already exists.', 1;

            IF EXISTS (SELECT 1 FROM dbo.Students WHERE RollNumber = @RollNumber OR AdmissionNumber = @AdmissionNumber)
                THROW 51002, 'Student roll number or admission number already exists.', 1;

            BEGIN TRANSACTION;

            INSERT INTO dbo.ApplicationUsers (UserName, PasswordSalt, PasswordHash, FullName, RoleName)
            VALUES (@UserName, @PasswordSalt, @PasswordHash, @FullName, N'Student');

            DECLARE @UserId INT = CONVERT(INT, SCOPE_IDENTITY());

            INSERT INTO dbo.Students
                (UserId, RollNumber, AdmissionNumber, FullName, Email, PhoneNumber, Department, CurrentYear)
            VALUES
                (@UserId, @RollNumber, @AdmissionNumber, @FullName, @Email, @PhoneNumber, @Department, @CurrentYear);

            DECLARE @StudentId INT = CONVERT(INT, SCOPE_IDENTITY());

            INSERT INTO dbo.StudentFees (StudentId, FeeStructureId, TotalAmount, PaidAmount, FeeStatus)
            SELECT @StudentId, fs.FeeStructureId, fs.AnnualFee, 0, N'Pending'
            FROM dbo.Departments d
            INNER JOIN dbo.FeeStructures fs ON fs.DepartmentId = d.DepartmentId
            WHERE d.DepartmentCode = @Department
              AND fs.AcademicYear = @CurrentYear
              AND fs.IsActive = 1;

            COMMIT TRANSACTION;

            SELECT
                @StudentId AS StudentId,
                @UserId AS UserId,
                @RollNumber AS RollNumber,
                @FullName AS FullName,
                @Email AS Email,
                @Department AS Department,
                @CurrentYear AS CurrentYear;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_UpsertStudentMark
            @TeacherUserId INT,
            @StudentId INT,
            @SubjectId INT,
            @InternalMarks DECIMAL(5,2),
            @ExternalMarks DECIMAL(5,2)
        AS
        BEGIN
            SET NOCOUNT ON;

            DECLARE @TeacherId INT;
            SELECT @TeacherId = TeacherId FROM dbo.Teachers WHERE UserId = @TeacherUserId AND IsActive = 1;

            IF @TeacherId IS NULL
                THROW 52000, 'Only active teachers can update marks.', 1;

            IF NOT EXISTS (SELECT 1 FROM dbo.TeacherSubjects WHERE TeacherId = @TeacherId AND SubjectId = @SubjectId)
                THROW 52001, 'Teacher is not assigned to this subject.', 1;

            DECLARE @StudentYear TINYINT;
            SELECT @StudentYear = CurrentYear FROM dbo.Students WHERE StudentId = @StudentId AND IsActive = 1;

            IF @StudentYear IS NULL
                THROW 52002, 'Student not found or inactive.', 1;

            DECLARE @SubjectYear TINYINT;
            SELECT @SubjectYear = AcademicYear FROM dbo.Subjects WHERE SubjectId = @SubjectId AND IsActive = 1;

            IF @SubjectYear IS NULL
                THROW 52003, 'Subject not found or inactive.', 1;

            IF @StudentYear <> @SubjectYear
                THROW 52004, 'Marks can be updated only for subjects in the student current year.', 1;

            IF EXISTS (SELECT 1 FROM dbo.StudentMarks WHERE StudentId = @StudentId AND SubjectId = @SubjectId)
            BEGIN
                UPDATE dbo.StudentMarks
                SET InternalMarks = @InternalMarks,
                    ExternalMarks = @ExternalMarks,
                    AcademicYear = @SubjectYear,
                    UpdatedByTeacherId = @TeacherId,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHERE StudentId = @StudentId
                  AND SubjectId = @SubjectId;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.StudentMarks
                    (StudentId, SubjectId, AcademicYear, InternalMarks, ExternalMarks, UpdatedByTeacherId)
                VALUES
                    (@StudentId, @SubjectId, @SubjectYear, @InternalMarks, @ExternalMarks, @TeacherId);
            END

            SELECT
                m.MarkId,
                m.StudentId,
                s.FullName AS StudentName,
                m.SubjectId,
                sub.SubjectCode,
                sub.SubjectName,
                m.AcademicYear,
                m.InternalMarks,
                m.ExternalMarks,
                (m.InternalMarks + m.ExternalMarks) AS TotalMarks,
                m.UpdatedAtUtc
            FROM dbo.StudentMarks m
            INNER JOIN dbo.Students s ON s.StudentId = m.StudentId
            INNER JOIN dbo.Subjects sub ON sub.SubjectId = m.SubjectId
            WHERE m.StudentId = @StudentId
              AND m.SubjectId = @SubjectId;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetStudentMarks
            @RequestingUserId INT,
            @RequestingRole NVARCHAR(30),
            @StudentId INT = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            DECLARE @EffectiveStudentId INT = @StudentId;
            DECLARE @StudentCurrentYear TINYINT;

            IF @RequestingRole = N'Student'
            BEGIN
                SELECT
                    @EffectiveStudentId = StudentId,
                    @StudentCurrentYear = CurrentYear
                FROM dbo.Students
                WHERE UserId = @RequestingUserId
                  AND IsActive = 1;
            END
            ELSE
            BEGIN
                SELECT @StudentCurrentYear = CurrentYear
                FROM dbo.Students
                WHERE StudentId = @EffectiveStudentId
                  AND IsActive = 1;
            END

            IF @EffectiveStudentId IS NULL OR @StudentCurrentYear IS NULL
                THROW 53000, 'Student not found for mark lookup.', 1;

            SELECT
                m.MarkId,
                m.StudentId,
                s.FullName AS StudentName,
                m.SubjectId,
                sub.SubjectCode,
                sub.SubjectName,
                m.AcademicYear,
                m.InternalMarks,
                m.ExternalMarks,
                (m.InternalMarks + m.ExternalMarks) AS TotalMarks,
                m.UpdatedAtUtc
            FROM dbo.StudentMarks m
            INNER JOIN dbo.Students s ON s.StudentId = m.StudentId
            INNER JOIN dbo.Subjects sub ON sub.SubjectId = m.SubjectId
            WHERE m.StudentId = @EffectiveStudentId
              AND m.AcademicYear = @StudentCurrentYear
              AND
              (
                  @RequestingRole IN (N'Admin', N'Student')
                  OR EXISTS
                  (
                      SELECT 1
                      FROM dbo.Teachers t
                      INNER JOIN dbo.TeacherSubjects ts ON ts.TeacherId = t.TeacherId
                      WHERE t.UserId = @RequestingUserId
                        AND ts.SubjectId = m.SubjectId
                  )
              )
            ORDER BY sub.SubjectCode;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetSubjectsForYear
            @AcademicYear TINYINT = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                SubjectId,
                SubjectCode,
                SubjectName,
                AcademicYear,
                Department
            FROM dbo.Subjects
            WHERE IsActive = 1
              AND (@AcademicYear IS NULL OR AcademicYear = @AcademicYear)
            ORDER BY AcademicYear, SubjectCode;
        END
        """,

        """
        IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Departments
            (
                DepartmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
                DepartmentCode NVARCHAR(20) NOT NULL,
                DepartmentName NVARCHAR(120) NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_Departments_IsActive DEFAULT 1,
                CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Departments_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT UQ_Departments_DepartmentCode UNIQUE (DepartmentCode)
            );
        END

        IF OBJECT_ID(N'dbo.FeeStructures', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.FeeStructures
            (
                FeeStructureId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FeeStructures PRIMARY KEY,
                DepartmentId INT NOT NULL,
                AcademicYear TINYINT NOT NULL,
                AnnualFee DECIMAL(12,2) NOT NULL,
                IsActive BIT NOT NULL CONSTRAINT DF_FeeStructures_IsActive DEFAULT 1,
                CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_FeeStructures_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT CK_FeeStructures_AcademicYear CHECK (AcademicYear BETWEEN 1 AND 4),
                CONSTRAINT CK_FeeStructures_AnnualFee CHECK (AnnualFee >= 0)
            );
        END

        IF OBJECT_ID(N'dbo.StudentFees', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.StudentFees
            (
                StudentFeeId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudentFees PRIMARY KEY,
                StudentId INT NOT NULL,
                FeeStructureId INT NOT NULL,
                TotalAmount DECIMAL(12,2) NOT NULL,
                PaidAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_StudentFees_PaidAmount DEFAULT 0,
                FeeStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_StudentFees_FeeStatus DEFAULT N'Pending',
                LastPaymentDateUtc DATETIME2 NULL,
                CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_StudentFees_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
                UpdatedAtUtc DATETIME2 NULL,
                CONSTRAINT CK_StudentFees_Amounts CHECK (TotalAmount >= 0 AND PaidAmount >= 0 AND PaidAmount <= TotalAmount),
                CONSTRAINT CK_StudentFees_Status CHECK (FeeStatus IN (N'Pending', N'Partial', N'Paid'))
            );
        END

        IF OBJECT_ID(N'dbo.FeePayments', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.FeePayments
            (
                FeePaymentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FeePayments PRIMARY KEY,
                StudentFeeId INT NOT NULL,
                Amount DECIMAL(12,2) NOT NULL,
                PaymentMode NVARCHAR(40) NULL,
                ReferenceNumber NVARCHAR(80) NULL,
                Remarks NVARCHAR(300) NULL,
                ReceivedByUserId INT NOT NULL,
                PaidAtUtc DATETIME2 NOT NULL CONSTRAINT DF_FeePayments_PaidAtUtc DEFAULT SYSUTCDATETIME(),
                CONSTRAINT CK_FeePayments_Amount CHECK (Amount > 0)
            );
        END

        IF COL_LENGTH(N'dbo.Students', N'DateOfBirth') IS NULL
            ALTER TABLE dbo.Students ADD DateOfBirth DATE NULL;
        IF COL_LENGTH(N'dbo.Students', N'Gender') IS NULL
            ALTER TABLE dbo.Students ADD Gender NVARCHAR(20) NULL;
        IF COL_LENGTH(N'dbo.Students', N'Address') IS NULL
            ALTER TABLE dbo.Students ADD Address NVARCHAR(500) NULL;
        IF COL_LENGTH(N'dbo.Students', N'GuardianName') IS NULL
            ALTER TABLE dbo.Students ADD GuardianName NVARCHAR(160) NULL;
        IF COL_LENGTH(N'dbo.Students', N'GuardianPhone') IS NULL
            ALTER TABLE dbo.Students ADD GuardianPhone NVARCHAR(20) NULL;
        IF COL_LENGTH(N'dbo.Students', N'AdmissionDate') IS NULL
            ALTER TABLE dbo.Students ADD AdmissionDate DATE NULL;
        """,

        """
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_FeeStructures_Departments')
            ALTER TABLE dbo.FeeStructures ADD CONSTRAINT FK_FeeStructures_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentFees_Students')
            ALTER TABLE dbo.StudentFees ADD CONSTRAINT FK_StudentFees_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentFees_FeeStructures')
            ALTER TABLE dbo.StudentFees ADD CONSTRAINT FK_StudentFees_FeeStructures FOREIGN KEY (FeeStructureId) REFERENCES dbo.FeeStructures(FeeStructureId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_FeePayments_StudentFees')
            ALTER TABLE dbo.FeePayments ADD CONSTRAINT FK_FeePayments_StudentFees FOREIGN KEY (StudentFeeId) REFERENCES dbo.StudentFees(StudentFeeId);

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_FeePayments_ApplicationUsers')
            ALTER TABLE dbo.FeePayments ADD CONSTRAINT FK_FeePayments_ApplicationUsers FOREIGN KEY (ReceivedByUserId) REFERENCES dbo.ApplicationUsers(UserId);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_FeeStructures_Department_Year' AND object_id = OBJECT_ID(N'dbo.FeeStructures'))
            CREATE UNIQUE INDEX UX_FeeStructures_Department_Year ON dbo.FeeStructures(DepartmentId, AcademicYear);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_StudentFees_Student_Structure' AND object_id = OBJECT_ID(N'dbo.StudentFees'))
            CREATE UNIQUE INDEX UX_StudentFees_Student_Structure ON dbo.StudentFees(StudentId, FeeStructureId);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_Department_Year' AND object_id = OBJECT_ID(N'dbo.Students'))
            CREATE INDEX IX_Students_Department_Year ON dbo.Students(Department, CurrentYear) INCLUDE(FullName, RollNumber, IsActive);
        """,

        """
        INSERT INTO dbo.Departments (DepartmentCode, DepartmentName)
        SELECT seed.DepartmentCode, seed.DepartmentName
        FROM
        (
            VALUES
                (N'CSE', N'Computer Science and Engineering'),
                (N'ECE', N'Electronics and Communication Engineering'),
                (N'EEE', N'Electrical and Electronics Engineering'),
                (N'MECH', N'Mechanical Engineering'),
                (N'CIVIL', N'Civil Engineering')
        ) seed(DepartmentCode, DepartmentName)
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.Departments d
            WHERE d.DepartmentCode = seed.DepartmentCode
        );

        INSERT INTO dbo.FeeStructures (DepartmentId, AcademicYear, AnnualFee)
        SELECT d.DepartmentId, seed.AcademicYear, seed.AnnualFee
        FROM dbo.Departments d
        INNER JOIN
        (
            VALUES
                (N'CSE', 1, CONVERT(DECIMAL(12,2), 85000)),
                (N'CSE', 2, CONVERT(DECIMAL(12,2), 88000)),
                (N'CSE', 3, CONVERT(DECIMAL(12,2), 92000)),
                (N'CSE', 4, CONVERT(DECIMAL(12,2), 95000)),
                (N'ECE', 1, CONVERT(DECIMAL(12,2), 78000)),
                (N'EEE', 1, CONVERT(DECIMAL(12,2), 76000)),
                (N'MECH', 1, CONVERT(DECIMAL(12,2), 72000)),
                (N'CIVIL', 1, CONVERT(DECIMAL(12,2), 70000))
        ) seed(DepartmentCode, AcademicYear, AnnualFee) ON seed.DepartmentCode = d.DepartmentCode
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.FeeStructures fs
            WHERE fs.DepartmentId = d.DepartmentId
              AND fs.AcademicYear = seed.AcademicYear
        );

        UPDATE s
        SET DateOfBirth = COALESCE(s.DateOfBirth, seed.DateOfBirth),
            Gender = COALESCE(s.Gender, seed.Gender),
            Address = COALESCE(s.Address, seed.Address),
            GuardianName = COALESCE(s.GuardianName, seed.GuardianName),
            GuardianPhone = COALESCE(s.GuardianPhone, seed.GuardianPhone),
            AdmissionDate = COALESCE(s.AdmissionDate, seed.AdmissionDate)
        FROM dbo.Students s
        INNER JOIN
        (
            VALUES
                (N'CSE-2026-001', CONVERT(DATE, '2008-04-12'), N'Male', N'Hyderabad', N'Ramesh Reddy', N'9000000001', CONVERT(DATE, '2026-06-01')),
                (N'CSE-2025-014', CONVERT(DATE, '2007-08-19'), N'Female', N'Bengaluru', N'Sunil Sharma', N'9000000002', CONVERT(DATE, '2025-06-01')),
                (N'CSE-2024-021', CONVERT(DATE, '2006-02-10'), N'Male', N'Chennai', N'Mohan Kumar', N'9000000003', CONVERT(DATE, '2024-06-01')),
                (N'CSE-2023-009', CONVERT(DATE, '2005-11-25'), N'Female', N'Pune', N'Rajesh Verma', N'9000000004', CONVERT(DATE, '2023-06-01'))
        ) seed(RollNumber, DateOfBirth, Gender, Address, GuardianName, GuardianPhone, AdmissionDate) ON seed.RollNumber = s.RollNumber;

        INSERT INTO dbo.StudentFees (StudentId, FeeStructureId, TotalAmount, PaidAmount, FeeStatus, LastPaymentDateUtc)
        SELECT s.StudentId,
               fs.FeeStructureId,
               fs.AnnualFee,
               seed.PaidAmount,
               CASE
                   WHEN seed.PaidAmount = 0 THEN N'Pending'
                   WHEN seed.PaidAmount >= fs.AnnualFee THEN N'Paid'
                   ELSE N'Partial'
               END,
               CASE WHEN seed.PaidAmount > 0 THEN SYSUTCDATETIME() ELSE NULL END
        FROM dbo.Students s
        INNER JOIN dbo.Departments d ON d.DepartmentCode = s.Department
        INNER JOIN dbo.FeeStructures fs ON fs.DepartmentId = d.DepartmentId AND fs.AcademicYear = s.CurrentYear
        INNER JOIN
        (
            VALUES
                (N'CSE-2026-001', CONVERT(DECIMAL(12,2), 25000)),
                (N'CSE-2025-014', CONVERT(DECIMAL(12,2), 88000)),
                (N'CSE-2024-021', CONVERT(DECIMAL(12,2), 0)),
                (N'CSE-2023-009', CONVERT(DECIMAL(12,2), 60000))
        ) seed(RollNumber, PaidAmount) ON seed.RollNumber = s.RollNumber
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.StudentFees sf
            WHERE sf.StudentId = s.StudentId
              AND sf.FeeStructureId = fs.FeeStructureId
        );
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetStudents
            @Department NVARCHAR(80) = NULL,
            @CurrentYear TINYINT = NULL,
            @IsActive BIT = NULL,
            @FeeStatus NVARCHAR(20) = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                s.StudentId,
                s.UserId,
                s.RollNumber,
                s.AdmissionNumber,
                s.FullName,
                s.Email,
                s.PhoneNumber,
                s.Department,
                s.CurrentYear,
                s.IsActive,
                s.CreatedAtUtc,
                s.DateOfBirth,
                s.Gender,
                s.Address,
                s.GuardianName,
                s.GuardianPhone,
                s.AdmissionDate,
                COALESCE(sf.FeeStatus, N'Pending') AS FeeStatus,
                COALESCE(sf.TotalAmount, 0) AS TotalFee,
                COALESCE(sf.PaidAmount, 0) AS PaidAmount,
                COALESCE(sf.TotalAmount - sf.PaidAmount, 0) AS BalanceAmount
            FROM dbo.Students s
            LEFT JOIN dbo.Departments d ON d.DepartmentCode = s.Department
            LEFT JOIN dbo.FeeStructures fs ON fs.DepartmentId = d.DepartmentId AND fs.AcademicYear = s.CurrentYear
            LEFT JOIN dbo.StudentFees sf ON sf.StudentId = s.StudentId AND sf.FeeStructureId = fs.FeeStructureId
            WHERE (@Department IS NULL OR s.Department = @Department)
              AND (@CurrentYear IS NULL OR s.CurrentYear = @CurrentYear)
              AND (@IsActive IS NULL OR s.IsActive = @IsActive)
              AND (@FeeStatus IS NULL OR COALESCE(sf.FeeStatus, N'Pending') = @FeeStatus)
            ORDER BY s.CurrentYear, s.Department, s.RollNumber;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetStudentProfile
            @StudentId INT
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                s.StudentId,
                s.UserId,
                s.RollNumber,
                s.AdmissionNumber,
                s.FullName,
                s.Email,
                s.PhoneNumber,
                s.Department,
                s.CurrentYear,
                s.IsActive,
                s.CreatedAtUtc,
                s.DateOfBirth,
                s.Gender,
                s.Address,
                s.GuardianName,
                s.GuardianPhone,
                s.AdmissionDate,
                COALESCE(sf.FeeStatus, N'Pending') AS FeeStatus,
                COALESCE(sf.TotalAmount, 0) AS TotalFee,
                COALESCE(sf.PaidAmount, 0) AS PaidAmount,
                COALESCE(sf.TotalAmount - sf.PaidAmount, 0) AS BalanceAmount
            FROM dbo.Students s
            LEFT JOIN dbo.Departments d ON d.DepartmentCode = s.Department
            LEFT JOIN dbo.FeeStructures fs ON fs.DepartmentId = d.DepartmentId AND fs.AcademicYear = s.CurrentYear
            LEFT JOIN dbo.StudentFees sf ON sf.StudentId = s.StudentId AND sf.FeeStructureId = fs.FeeStructureId
            WHERE s.StudentId = @StudentId;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_UpdateStudent
            @StudentId INT,
            @FullName NVARCHAR(160),
            @Email NVARCHAR(160),
            @PhoneNumber NVARCHAR(20) = NULL,
            @Department NVARCHAR(80),
            @CurrentYear TINYINT,
            @DateOfBirth DATE = NULL,
            @Gender NVARCHAR(20) = NULL,
            @Address NVARCHAR(500) = NULL,
            @GuardianName NVARCHAR(160) = NULL,
            @GuardianPhone NVARCHAR(20) = NULL,
            @AdmissionDate DATE = NULL,
            @IsActive BIT = 1
        AS
        BEGIN
            SET NOCOUNT ON;

            IF @CurrentYear NOT BETWEEN 1 AND 4
                THROW 54000, 'Current year must be between first and fourth year.', 1;

            IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentCode = @Department AND IsActive = 1)
                THROW 54001, 'Department does not exist or is inactive.', 1;

            UPDATE dbo.Students
            SET FullName = @FullName,
                Email = @Email,
                PhoneNumber = @PhoneNumber,
                Department = @Department,
                CurrentYear = @CurrentYear,
                DateOfBirth = @DateOfBirth,
                Gender = @Gender,
                Address = @Address,
                GuardianName = @GuardianName,
                GuardianPhone = @GuardianPhone,
                AdmissionDate = @AdmissionDate,
                IsActive = @IsActive
            WHERE StudentId = @StudentId;

            IF @@ROWCOUNT = 0
                THROW 54002, 'Student not found.', 1;

            INSERT INTO dbo.StudentFees (StudentId, FeeStructureId, TotalAmount, PaidAmount, FeeStatus)
            SELECT @StudentId, fs.FeeStructureId, fs.AnnualFee, 0, N'Pending'
            FROM dbo.Departments d
            INNER JOIN dbo.FeeStructures fs ON fs.DepartmentId = d.DepartmentId
            WHERE d.DepartmentCode = @Department
              AND fs.AcademicYear = @CurrentYear
              AND fs.IsActive = 1
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM dbo.StudentFees sf
                  WHERE sf.StudentId = @StudentId
                    AND sf.FeeStructureId = fs.FeeStructureId
              );

            EXEC dbo.usp_GetStudentProfile @StudentId = @StudentId;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_DeactivateStudent
            @StudentId INT
        AS
        BEGIN
            SET NOCOUNT ON;

            UPDATE dbo.Students SET IsActive = 0 WHERE StudentId = @StudentId;

            IF @@ROWCOUNT = 0
                THROW 54003, 'Student not found.', 1;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetDepartments
            @IncludeInactive BIT = 0
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT DepartmentId, DepartmentCode, DepartmentName, IsActive
            FROM dbo.Departments
            WHERE @IncludeInactive = 1 OR IsActive = 1
            ORDER BY DepartmentCode;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_UpsertDepartment
            @DepartmentId INT = NULL,
            @DepartmentCode NVARCHAR(20),
            @DepartmentName NVARCHAR(120),
            @IsActive BIT = 1
        AS
        BEGIN
            SET NOCOUNT ON;

            IF @DepartmentId IS NULL OR @DepartmentId = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentCode = @DepartmentCode)
                    THROW 55000, 'Department code already exists.', 1;

                INSERT INTO dbo.Departments (DepartmentCode, DepartmentName, IsActive)
                VALUES (@DepartmentCode, @DepartmentName, @IsActive);

                SET @DepartmentId = CONVERT(INT, SCOPE_IDENTITY());
            END
            ELSE
            BEGIN
                UPDATE dbo.Departments
                SET DepartmentCode = @DepartmentCode,
                    DepartmentName = @DepartmentName,
                    IsActive = @IsActive
                WHERE DepartmentId = @DepartmentId;

                IF @@ROWCOUNT = 0
                    THROW 55001, 'Department not found.', 1;
            END

            SELECT DepartmentId, DepartmentCode, DepartmentName, IsActive
            FROM dbo.Departments
            WHERE DepartmentId = @DepartmentId;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetStudentFeeSummary
            @StudentId INT = NULL
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                sf.StudentFeeId,
                s.StudentId,
                s.RollNumber,
                s.FullName AS StudentName,
                s.Department,
                s.CurrentYear,
                sf.TotalAmount,
                sf.PaidAmount,
                (sf.TotalAmount - sf.PaidAmount) AS BalanceAmount,
                sf.FeeStatus,
                sf.LastPaymentDateUtc
            FROM dbo.StudentFees sf
            INNER JOIN dbo.Students s ON s.StudentId = sf.StudentId
            WHERE @StudentId IS NULL OR s.StudentId = @StudentId
            ORDER BY s.Department, s.CurrentYear, s.RollNumber;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_RecordFeePayment
            @StudentId INT,
            @Amount DECIMAL(12,2),
            @PaymentMode NVARCHAR(40) = NULL,
            @ReferenceNumber NVARCHAR(80) = NULL,
            @Remarks NVARCHAR(300) = NULL,
            @ReceivedByUserId INT
        AS
        BEGIN
            SET NOCOUNT ON;

            IF @Amount <= 0
                THROW 56000, 'Payment amount must be greater than zero.', 1;

            DECLARE @StudentFeeId INT;
            DECLARE @Balance DECIMAL(12,2);

            SELECT TOP 1
                @StudentFeeId = sf.StudentFeeId,
                @Balance = sf.TotalAmount - sf.PaidAmount
            FROM dbo.StudentFees sf
            INNER JOIN dbo.Students s ON s.StudentId = sf.StudentId
            WHERE s.StudentId = @StudentId
            ORDER BY sf.StudentFeeId DESC;

            IF @StudentFeeId IS NULL
                THROW 56001, 'Fee record not found for student.', 1;

            IF @Amount > @Balance
                THROW 56002, 'Payment amount cannot exceed pending balance.', 1;

            INSERT INTO dbo.FeePayments
                (StudentFeeId, Amount, PaymentMode, ReferenceNumber, Remarks, ReceivedByUserId)
            VALUES
                (@StudentFeeId, @Amount, @PaymentMode, @ReferenceNumber, @Remarks, @ReceivedByUserId);

            UPDATE dbo.StudentFees
            SET PaidAmount = PaidAmount + @Amount,
                FeeStatus = CASE
                    WHEN PaidAmount + @Amount = TotalAmount THEN N'Paid'
                    WHEN PaidAmount + @Amount = 0 THEN N'Pending'
                    ELSE N'Partial'
                END,
                LastPaymentDateUtc = SYSUTCDATETIME(),
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE StudentFeeId = @StudentFeeId;

            EXEC dbo.usp_GetStudentFeeSummary @StudentId = @StudentId;
        END
        """,

        """
        CREATE OR ALTER PROCEDURE dbo.usp_GetFeeDashboardSummary
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT
                FeeStatus,
                COUNT(1) AS StudentCount,
                SUM(TotalAmount) AS TotalFee,
                SUM(PaidAmount) AS PaidAmount,
                SUM(TotalAmount - PaidAmount) AS BalanceAmount
            FROM dbo.StudentFees
            GROUP BY FeeStatus
            ORDER BY FeeStatus;
        END
        """
    ];
}
