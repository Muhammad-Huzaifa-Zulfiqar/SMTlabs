/* =====================================================================
   FormForge – Lab 10 – MS SQL Server database script
   Run in SQL Server Management Studio (SSMS) or Azure Data Studio.
   (Optional: the API also creates these tables itself on first run.)
   ===================================================================== */

IF DB_ID('FormForgeDb') IS NULL
    CREATE DATABASE FormForgeDb;
GO

USE FormForgeDb;
GO

/* ---------- Users (Form Owners) – UC-02 ---------- */
CREATE TABLE dbo.Users
(
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Email         NVARCHAR(256)     NOT NULL,
    PasswordHash  NVARCHAR(MAX)     NOT NULL,          -- salted PBKDF2 hash, never the password (NFR-8)
    [Plan]        NVARCHAR(20)      NOT NULL CONSTRAINT DF_Users_Plan DEFAULT ('Free'),
    MonthlyQuota  INT               NOT NULL CONSTRAINT DF_Users_Quota DEFAULT (50),   -- NFR-12
    CreatedAt     DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME())
);
CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
GO

/* ---------- Forms – UC-03 / UC-04 ---------- */
CREATE TABLE dbo.Forms
(
    Id                 NVARCHAR(12)  NOT NULL CONSTRAINT PK_Forms PRIMARY KEY,   -- used in /f/{id}
    OwnerId            INT           NOT NULL,
    Name               NVARCHAR(100) NOT NULL,
    NotificationEmail  NVARCHAR(256) NULL,
    AllowedDomain      NVARCHAR(253) NULL,
    RecaptchaEnabled   BIT           NOT NULL CONSTRAINT DF_Forms_Recaptcha DEFAULT (0),
    CreatedAt          DATETIME2     NOT NULL CONSTRAINT DF_Forms_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Forms_Users_OwnerId FOREIGN KEY (OwnerId)
        REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Forms_OwnerId ON dbo.Forms(OwnerId);
GO

/* ---------- Submissions – UC-01 / UC-05 (FR-7) ---------- */
CREATE TABLE dbo.Submissions
(
    Id         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Submissions PRIMARY KEY,
    FormId     NVARCHAR(12)  NOT NULL,
    DataJson   NVARCHAR(MAX) NOT NULL,                 -- submitted fields as JSON
    IsSpam     BIT           NOT NULL,
    IpHash     NVARCHAR(64)  NOT NULL,                 -- salted SHA-256, raw IP never stored (NFR-10)
    CreatedAt  DATETIME2     NOT NULL CONSTRAINT DF_Submissions_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Submissions_Forms_FormId FOREIGN KEY (FormId)
        REFERENCES dbo.Forms(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Submissions_DataJson CHECK (ISJSON(DataJson) = 1)
);
CREATE INDEX IX_Submissions_FormId_CreatedAt ON dbo.Submissions(FormId, CreatedAt);
GO

/* ---------- Webhooks – UC-07 (FR-14) ---------- */
CREATE TABLE dbo.Webhooks
(
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Webhooks PRIMARY KEY,
    FormId     NVARCHAR(12)   NOT NULL,
    Url        NVARCHAR(2048) NOT NULL,
    IsActive   BIT            NOT NULL CONSTRAINT DF_Webhooks_IsActive DEFAULT (1),
    CreatedAt  DATETIME2      NOT NULL CONSTRAINT DF_Webhooks_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Webhooks_Forms_FormId FOREIGN KEY (FormId)
        REFERENCES dbo.Forms(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Webhooks_FormId ON dbo.Webhooks(FormId);
GO

/* ---------- WebhookLogs – UC-07 (FR-15) ---------- */
CREATE TABLE dbo.WebhookLogs
(
    Id            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WebhookLogs PRIMARY KEY,
    WebhookId     INT           NOT NULL,
    SubmissionId  BIGINT        NOT NULL,
    StatusCode    INT           NULL,
    Success       BIT           NOT NULL,
    Error         NVARCHAR(500) NULL,
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_WebhookLogs_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_WebhookLogs_Webhooks_WebhookId FOREIGN KEY (WebhookId)
        REFERENCES dbo.Webhooks(Id) ON DELETE CASCADE
);
CREATE INDEX IX_WebhookLogs_WebhookId ON dbo.WebhookLogs(WebhookId);
GO

/* ---------- Useful queries for the lab report ---------- */
-- SELECT * FROM dbo.Users;
-- SELECT * FROM dbo.Forms;
-- SELECT Id, FormId, IsSpam, IpHash, CreatedAt, DataJson FROM dbo.Submissions ORDER BY CreatedAt DESC;
-- SELECT s.Id, JSON_VALUE(s.DataJson, '$.name') AS Name, JSON_VALUE(s.DataJson, '$.email') AS Email
--   FROM dbo.Submissions s WHERE s.IsSpam = 0;
-- SELECT * FROM dbo.WebhookLogs ORDER BY CreatedAt DESC;
