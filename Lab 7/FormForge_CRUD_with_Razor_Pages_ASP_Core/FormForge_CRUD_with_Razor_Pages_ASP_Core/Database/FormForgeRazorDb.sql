/* FormForge – CRUD with Razor Pages – MS SQL Server script
   Optional: the app creates these tables itself on first run (EnsureCreated). */
IF DB_ID('FormForgeRazorDb') IS NULL CREATE DATABASE FormForgeRazorDb;
GO
USE FormForgeRazorDb;
GO
CREATE TABLE dbo.Forms
(
    Id                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Forms PRIMARY KEY,
    Name              NVARCHAR(100) NOT NULL,
    Description       NVARCHAR(300) NULL,
    NotificationEmail NVARCHAR(256) NULL,
    AllowedDomain     NVARCHAR(253) NULL,
    RecaptchaEnabled  BIT NOT NULL CONSTRAINT DF_Forms_Recaptcha DEFAULT (0),
    IsActive          BIT NOT NULL CONSTRAINT DF_Forms_IsActive DEFAULT (1),
    CreatedAt         DATETIME2 NOT NULL CONSTRAINT DF_Forms_CreatedAt DEFAULT (SYSDATETIME())
);
GO
CREATE TABLE dbo.Submissions
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Submissions PRIMARY KEY,
    FormId      INT NOT NULL,
    SenderName  NVARCHAR(100) NOT NULL,
    SenderEmail NVARCHAR(256) NOT NULL,
    Message     NVARCHAR(2000) NOT NULL,
    IsSpam      BIT NOT NULL CONSTRAINT DF_Submissions_IsSpam DEFAULT (0),
    SubmittedAt DATETIME2 NOT NULL CONSTRAINT DF_Submissions_SubmittedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Submissions_Forms_FormId FOREIGN KEY (FormId) REFERENCES dbo.Forms(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Submissions_FormId ON dbo.Submissions(FormId);
GO
-- Check data after CRUD operations:
-- SELECT * FROM dbo.Forms;
-- SELECT s.*, f.Name AS FormName FROM dbo.Submissions s JOIN dbo.Forms f ON f.Id = s.FormId ORDER BY s.SubmittedAt DESC;
