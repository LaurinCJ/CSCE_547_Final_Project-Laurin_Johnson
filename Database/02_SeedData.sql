USE FinalProject_GameLibrary;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.PlayStatuses WHERE Id = 1)
    INSERT dbo.PlayStatuses (Id, Name) VALUES (1, N'Backlog');
IF NOT EXISTS (SELECT 1 FROM dbo.PlayStatuses WHERE Id = 2)
    INSERT dbo.PlayStatuses (Id, Name) VALUES (2, N'Playing');
IF NOT EXISTS (SELECT 1 FROM dbo.PlayStatuses WHERE Id = 3)
    INSERT dbo.PlayStatuses (Id, Name) VALUES (3, N'Completed');
IF NOT EXISTS (SELECT 1 FROM dbo.PlayStatuses WHERE Id = 4)
    INSERT dbo.PlayStatuses (Id, Name) VALUES (4, N'On hold');
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationConfiguration WHERE Id = 1)
    INSERT dbo.ApplicationConfiguration (Id, [Key], [Value])
    VALUES (1, N'ApplicationTitle', N'Video Game Library');
IF NOT EXISTS (SELECT 1 FROM dbo.Games WHERE Title = N'Sonic Mania')
    INSERT dbo.Games (Title, ReleaseYear, PlayStatusId, Notes)
    VALUES (N'Sonic Mania', 2017, 3, N'2D platform game');
IF NOT EXISTS (SELECT 1 FROM dbo.Games WHERE Title = N'Stardew Valley')
    INSERT dbo.Games (Title, ReleaseYear, PlayStatusId, Notes)
    VALUES (N'Stardew Valley', 2016, 2, N'Farming and life simulation');
IF NOT EXISTS (SELECT 1 FROM dbo.Platforms WHERE Name = N'PC')
    INSERT dbo.Platforms (Name, Manufacturer) VALUES (N'PC', N'Various');
IF NOT EXISTS (SELECT 1 FROM dbo.Platforms WHERE Name = N'Nintendo Switch')
    INSERT dbo.Platforms (Name, Manufacturer) VALUES (N'Nintendo Switch', N'Nintendo');
GO

--Both sample games are available on both sample platforms.
--Find their actual IDs instead of assuming identity values.
--Insert only associations that do not already exist.
INSERT dbo.GamePlatforms (GameId, PlatformId)
SELECT g.Id, p.Id
FROM dbo.Games AS g
CROSS JOIN dbo.Platforms AS p
WHERE g.Title IN (N'Sonic Mania', N'Stardew Valley')
  AND p.Name IN (N'PC', N'Nintendo Switch')
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.GamePlatforms AS gp
      WHERE gp.GameId = g.Id
        AND gp.PlatformId = p.Id
  );
GO
