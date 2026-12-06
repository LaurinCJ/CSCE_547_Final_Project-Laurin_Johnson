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
--Each game can have multiple platforms, and each platform can have multiple games.
IF OBJECT_ID(N'dbo.GamePlatforms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GamePlatforms (
        GameId int NOT NULL,
        PlatformId int NOT NULL,

        --The same game/platform pair cannot be inserted twice.
        CONSTRAINT PK_GamePlatforms
            PRIMARY KEY (GameId, PlatformId),

        --Deleting a game removes its associations, preserving the platforms.
        CONSTRAINT FK_GamePlatforms_Games
            FOREIGN KEY (GameId) REFERENCES dbo.Games(Id)
            ON DELETE CASCADE,

        --Deleting a platform removes its associations, preserving the games.
        CONSTRAINT FK_GamePlatforms_Platforms
            FOREIGN KEY (PlatformId) REFERENCES dbo.Platforms(Id)
            ON DELETE CASCADE
    );
END;
GO
