IF DB_ID(N'FastSocietiesDb') IS NULL
BEGIN
    CREATE DATABASE FastSocietiesDb;
END
GO

USE FastSocietiesDb;
GO

IF OBJECT_ID(N'dbo.EventRegistrations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EventRegistrations
    (
        RegistrationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EventRegistrations PRIMARY KEY,
        EventId INT NOT NULL,
        UserId INT NOT NULL,
        TicketCode NVARCHAR(40) NOT NULL,
        RegisteredAt DATETIME2 NOT NULL CONSTRAINT DF_EventRegistrations_RegisteredAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.Announcements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Announcements
    (
        AnnouncementId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Announcements PRIMARY KEY,
        SocietyId INT NULL,
        PostedByUserId INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Body NVARCHAR(1000) NOT NULL,
        PostedAt DATETIME2 NOT NULL CONSTRAINT DF_Announcements_PostedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.SocietyTasks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SocietyTasks
    (
        TaskId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SocietyTasks PRIMARY KEY,
        SocietyId INT NOT NULL,
        AssignedToUserId INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Description NVARCHAR(1000) NOT NULL CONSTRAINT DF_SocietyTasks_Description DEFAULT N'',
        DueDate DATETIME2 NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT CK_SocietyTasks_Status CHECK (Status IN (N'Open', N'InProgress', N'Completed', N'Blocked')),
        AssignedAt DATETIME2 NOT NULL CONSTRAINT DF_SocietyTasks_AssignedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.SocietyEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SocietyEvents
    (
        EventId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SocietyEvents PRIMARY KEY,
        SocietyId INT NOT NULL,
        Title NVARCHAR(150) NOT NULL,
        Description NVARCHAR(1000) NOT NULL CONSTRAINT DF_SocietyEvents_Description DEFAULT N'',
        Venue NVARCHAR(120) NOT NULL,
        StartsAt DATETIME2 NOT NULL,
        Capacity INT NOT NULL CONSTRAINT CK_SocietyEvents_Capacity CHECK (Capacity > 0),
        Status NVARCHAR(30) NOT NULL CONSTRAINT CK_SocietyEvents_Status CHECK (Status IN (N'Draft', N'PendingApproval', N'Approved', N'Cancelled')),
        ApprovedByAdminId INT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SocietyEvents_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.Memberships', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Memberships
    (
        MembershipId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Memberships PRIMARY KEY,
        UserId INT NOT NULL,
        SocietyId INT NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT CK_Memberships_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected')),
        RoleInSociety NVARCHAR(40) NOT NULL CONSTRAINT DF_Memberships_Role DEFAULT N'Member',
        RequestedAt DATETIME2 NOT NULL CONSTRAINT DF_Memberships_RequestedAt DEFAULT SYSUTCDATETIME(),
        ReviewedAt DATETIME2 NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Societies', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Societies
    (
        SocietyId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Societies PRIMARY KEY,
        SocietyName NVARCHAR(120) NOT NULL,
        Category NVARCHAR(80) NOT NULL,
        Description NVARCHAR(1000) NOT NULL CONSTRAINT DF_Societies_Description DEFAULT N'',
        HeadUserId INT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT CK_Societies_Status CHECK (Status IN (N'Pending', N'Active', N'Suspended', N'Deleted')),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Societies_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        FullName NVARCHAR(120) NOT NULL,
        Email NVARCHAR(160) NOT NULL,
        PasswordHash NVARCHAR(128) NOT NULL,
        Role NVARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Student', N'SocietyHead', N'Admin')),
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Societies_Users_Head')
BEGIN
    ALTER TABLE dbo.Societies ADD CONSTRAINT FK_Societies_Users_Head FOREIGN KEY (HeadUserId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Memberships_Users')
BEGIN
    ALTER TABLE dbo.Memberships ADD CONSTRAINT FK_Memberships_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Memberships_Societies')
BEGIN
    ALTER TABLE dbo.Memberships ADD CONSTRAINT FK_Memberships_Societies FOREIGN KEY (SocietyId) REFERENCES dbo.Societies(SocietyId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SocietyEvents_Societies')
BEGIN
    ALTER TABLE dbo.SocietyEvents ADD CONSTRAINT FK_SocietyEvents_Societies FOREIGN KEY (SocietyId) REFERENCES dbo.Societies(SocietyId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SocietyEvents_Users_ApprovedBy')
BEGIN
    ALTER TABLE dbo.SocietyEvents ADD CONSTRAINT FK_SocietyEvents_Users_ApprovedBy FOREIGN KEY (ApprovedByAdminId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_EventRegistrations_Events')
BEGIN
    ALTER TABLE dbo.EventRegistrations ADD CONSTRAINT FK_EventRegistrations_Events FOREIGN KEY (EventId) REFERENCES dbo.SocietyEvents(EventId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_EventRegistrations_Users')
BEGIN
    ALTER TABLE dbo.EventRegistrations ADD CONSTRAINT FK_EventRegistrations_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SocietyTasks_Societies')
BEGIN
    ALTER TABLE dbo.SocietyTasks ADD CONSTRAINT FK_SocietyTasks_Societies FOREIGN KEY (SocietyId) REFERENCES dbo.Societies(SocietyId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SocietyTasks_Users_AssignedTo')
BEGIN
    ALTER TABLE dbo.SocietyTasks ADD CONSTRAINT FK_SocietyTasks_Users_AssignedTo FOREIGN KEY (AssignedToUserId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Announcements_Societies')
BEGIN
    ALTER TABLE dbo.Announcements ADD CONSTRAINT FK_Announcements_Societies FOREIGN KEY (SocietyId) REFERENCES dbo.Societies(SocietyId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Announcements_Users_PostedBy')
BEGIN
    ALTER TABLE dbo.Announcements ADD CONSTRAINT FK_Announcements_Users_PostedBy FOREIGN KEY (PostedByUserId) REFERENCES dbo.Users(UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_Email' AND object_id = OBJECT_ID(N'dbo.Users'))
BEGIN
    CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users(Email);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Societies_Name' AND object_id = OBJECT_ID(N'dbo.Societies'))
BEGIN
    CREATE UNIQUE INDEX UX_Societies_Name ON dbo.Societies(SocietyName);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Memberships_ActiveRequest' AND object_id = OBJECT_ID(N'dbo.Memberships'))
BEGIN
    CREATE UNIQUE INDEX UX_Memberships_ActiveRequest ON dbo.Memberships(UserId, SocietyId) WHERE Status IN (N'Pending', N'Approved');
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_EventRegistrations_UserEvent' AND object_id = OBJECT_ID(N'dbo.EventRegistrations'))
BEGIN
    CREATE UNIQUE INDEX UX_EventRegistrations_UserEvent ON dbo.EventRegistrations(EventId, UserId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_EventRegistrations_TicketCode' AND object_id = OBJECT_ID(N'dbo.EventRegistrations'))
BEGIN
    CREATE UNIQUE INDEX UX_EventRegistrations_TicketCode ON dbo.EventRegistrations(TicketCode);
END
GO
