USE [School_Automation];
GO

-- 1. RoleTable
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RoleTable]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RoleTable](
        [RoleID] [int] IDENTITY(1,1) NOT NULL,
        [RoleName] [nvarchar](50) NOT NULL UNIQUE,
        [Description] [nvarchar](255) NULL,
     CONSTRAINT [PK_RoleTable] PRIMARY KEY CLUSTERED ([RoleID] ASC)
    );
END
GO

-- 2. PermissionTable
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PermissionTable]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PermissionTable](
        [PermissionID] [int] IDENTITY(1,1) NOT NULL,
        [PermissionName] [nvarchar](100) NOT NULL UNIQUE,
        [Description] [nvarchar](255) NULL,
     CONSTRAINT [PK_PermissionTable] PRIMARY KEY CLUSTERED ([PermissionID] ASC)
    );
END
GO

-- 3. RolePermissionTable
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RolePermissionTable]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RolePermissionTable](
        [RoleID] [int] NOT NULL,
        [PermissionID] [int] NOT NULL,
     CONSTRAINT [PK_RolePermissionTable] PRIMARY KEY CLUSTERED ([RoleID] ASC, [PermissionID] ASC),
     CONSTRAINT [FK_RolePermission_Role] FOREIGN KEY([RoleID]) REFERENCES [dbo].[RoleTable] ([RoleID]),
     CONSTRAINT [FK_RolePermission_Permission] FOREIGN KEY([PermissionID]) REFERENCES [dbo].[PermissionTable] ([PermissionID])
    );
END
GO

-- 4. UserRoleTable (Assuming UserTable exists with UserID as PK)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserRoleTable]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserRoleTable](
        [UserID] [int] NOT NULL,
        [RoleID] [int] NOT NULL,
     CONSTRAINT [PK_UserRoleTable] PRIMARY KEY CLUSTERED ([UserID] ASC, [RoleID] ASC),
     CONSTRAINT [FK_UserRole_User] FOREIGN KEY([UserID]) REFERENCES [dbo].[UserTable] ([UserID]),
     CONSTRAINT [FK_UserRole_Role] FOREIGN KEY([RoleID]) REFERENCES [dbo].[RoleTable] ([RoleID])
    );
END
GO

-- 5. AuditLogTable
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AuditLogTable]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AuditLogTable](
        [LogID] [int] IDENTITY(1,1) NOT NULL,
        [UserID] [int] NULL, -- Allow null for system actions or failed logins
        [ActionType] [nvarchar](50) NOT NULL,
        [EntityName] [nvarchar](50) NULL,
        [EntityID] [int] NULL,
        [Details] [nvarchar](max) NULL,
        [Timestamp] [datetime] NOT NULL DEFAULT GETDATE(),
     CONSTRAINT [PK_AuditLogTable] PRIMARY KEY CLUSTERED ([LogID] ASC)
    );
END
GO

-- Seeding Default Roles
IF NOT EXISTS (SELECT 1 FROM [dbo].[RoleTable] WHERE [RoleName] = 'Admin')
    INSERT INTO [dbo].[RoleTable] ([RoleName], [Description]) VALUES ('Admin', 'Full access to the system');

IF NOT EXISTS (SELECT 1 FROM [dbo].[RoleTable] WHERE [RoleName] = 'Teacher')
    INSERT INTO [dbo].[RoleTable] ([RoleName], [Description]) VALUES ('Teacher', 'Access to own classes, attendance, and results');

IF NOT EXISTS (SELECT 1 FROM [dbo].[RoleTable] WHERE [RoleName] = 'Student')
    INSERT INTO [dbo].[RoleTable] ([RoleName], [Description]) VALUES ('Student', 'Access to own records and notices');

IF NOT EXISTS (SELECT 1 FROM [dbo].[RoleTable] WHERE [RoleName] = 'Accountant')
    INSERT INTO [dbo].[RoleTable] ([RoleName], [Description]) VALUES ('Accountant', 'Access to fee and salary modules');

IF NOT EXISTS (SELECT 1 FROM [dbo].[RoleTable] WHERE [RoleName] = 'Receptionist')
    INSERT INTO [dbo].[RoleTable] ([RoleName], [Description]) VALUES ('Receptionist', 'Access to admissions and basic reports');
GO

-- Seeding Basic Permissions (can be expanded later)
IF NOT EXISTS (SELECT 1 FROM [dbo].[PermissionTable] WHERE [PermissionName] = 'ViewDashboard')
    INSERT INTO [dbo].[PermissionTable] ([PermissionName]) VALUES ('ViewDashboard');
GO
