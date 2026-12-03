USE master;
GO
IF DB_ID(N'FinalProject_GameLibrary') IS NULL
    EXEC(N'CREATE DATABASE [FinalProject_GameLibrary]');
GO
USE FinalProject_GameLibrary;
GO
IF OBJECT_ID(N'dbo.PlayStatuses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlayStatuses (
        Id int NOT NULL CONSTRAINT PK_PlayStatuses PRIMARY KEY,
        Name nvarchar(80) NOT NULL
    );
END;
GO
IF OBJECT_ID(N'dbo.ApplicationConfiguration', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicationConfiguration (
        Id int NOT NULL CONSTRAINT PK_ApplicationConfiguration PRIMARY KEY,
        [Key] nvarchar(100) NOT NULL CONSTRAINT UQ_ApplicationConfiguration_Key UNIQUE,
        [Value] nvarchar(250) NOT NULL
    );
END;
GO
IF OBJECT_ID(N'dbo.Games', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Games (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Games PRIMARY KEY,
        Title nvarchar(120) NOT NULL,
        ReleaseYear int NOT NULL,
        PlayStatusId int NOT NULL CONSTRAINT FK_Games_PlayStatuses REFERENCES dbo.PlayStatuses(Id),
        Notes nvarchar(1000) NOT NULL CONSTRAINT DF_Games_Notes DEFAULT N''
    );
END;
GO
IF OBJECT_ID(N'dbo.Platforms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Platforms (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Platforms PRIMARY KEY,
        Name nvarchar(80) NOT NULL,
        Manufacturer nvarchar(100) NOT NULL
    );
END;
GO
--STUDENT: Define dbo.GamePlatforms here, using GameId and PlatformId foreign keys.
--The pair must be unique. Deleting an association must preserve both main records.
--Choose how main-record deletion removes its associations before completing DeleteAsync.
PRINT 'Starter: GamePlatforms remains to be implemented; only four tables are created so far.';
GO
