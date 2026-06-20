-- 1. Create the Database
CREATE DATABASE CricketTournamentDB;

-- 2. Use the Database
USE CricketTournamentDB;

-- 3. Drop tables if they already exist (to avoid 'already exists' errors)
IF OBJECT_ID('dbo.Bowlings', 'U') IS NOT NULL DROP TABLE dbo.Bowlings;
IF OBJECT_ID('dbo.Battings', 'U') IS NOT NULL DROP TABLE dbo.Battings;
IF OBJECT_ID('dbo.CricketMatches', 'U') IS NOT NULL DROP TABLE dbo.CricketMatches;
IF OBJECT_ID('dbo.Players', 'U') IS NOT NULL DROP TABLE dbo.Players;
IF OBJECT_ID('dbo.Teams', 'U') IS NOT NULL DROP TABLE dbo.Teams;
IF OBJECT_ID('dbo.Tournaments', 'U') IS NOT NULL DROP TABLE dbo.Tournaments;
IF OBJECT_ID('dbo.Venues', 'U') IS NOT NULL DROP TABLE dbo.Venues;
IF OBJECT_ID('dbo.AppUsers', 'U') IS NOT NULL DROP TABLE dbo.AppUsers;

BEGIN TRANSACTION;

-- 4. Create AppUsers Table (User Login/Registration)
CREATE TABLE [AppUsers] (
    [UserID] int NOT NULL IDENTITY,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_AppUsers] PRIMARY KEY ([UserID])
);

-- 5. Create Teams Table
CREATE TABLE [Teams] (
    [TeamID] int NOT NULL IDENTITY,
    [TeamName] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Captain] nvarchar(max) NOT NULL,
    [CoachName] nvarchar(max) NOT NULL,
    [Founded] int NOT NULL,
    CONSTRAINT [PK_Teams] PRIMARY KEY ([TeamID])
);

-- 6. Create Tournaments Table
CREATE TABLE [Tournaments] (
    [TournamentID] int NOT NULL IDENTITY,
    [TournamentName] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Season] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    CONSTRAINT [PK_Tournaments] PRIMARY KEY ([TournamentID])
);

-- 7. Create Venues Table
CREATE TABLE [Venues] (
    [VenueID] int NOT NULL IDENTITY,
    [VenueName] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Capacity] int NOT NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueID])
);

-- 8. Create Players Table (References Teams)
CREATE TABLE [Players] (
    [PlayerID] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [TeamID] int NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [BattingStyle] nvarchar(max) NULL,
    [BowlingStyle] nvarchar(max) NULL,
    [Nationality] nvarchar(max) NULL,
    CONSTRAINT [PK_Players] PRIMARY KEY ([PlayerID]),
    CONSTRAINT [FK_Players_Teams_TeamID] FOREIGN KEY ([TeamID]) REFERENCES [Teams] ([TeamID]) ON DELETE CASCADE
);

-- 9. Create CricketMatches Table (References Tournaments, Teams, and Venues)
CREATE TABLE [CricketMatches] (
    [MatchID] int NOT NULL IDENTITY,
    [TournamentID] int NOT NULL,
    [Team1ID] int NOT NULL,
    [Team2ID] int NOT NULL,
    [VenueID] int NOT NULL,
    [MatchDate] datetime2 NOT NULL,
    [WinnerID] int NULL,
    [MatchType] nvarchar(max) NULL,
    [MatchStatus] nvarchar(max) NULL,
    CONSTRAINT [PK_CricketMatches] PRIMARY KEY ([MatchID]),
    CONSTRAINT [FK_CricketMatches_Teams_Team1ID] FOREIGN KEY ([Team1ID]) REFERENCES [Teams] ([TeamID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CricketMatches_Teams_Team2ID] FOREIGN KEY ([Team2ID]) REFERENCES [Teams] ([TeamID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CricketMatches_Teams_WinnerID] FOREIGN KEY ([WinnerID]) REFERENCES [Teams] ([TeamID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CricketMatches_Tournaments_TournamentID] FOREIGN KEY ([TournamentID]) REFERENCES [Tournaments] ([TournamentID]) ON DELETE CASCADE,
    CONSTRAINT [FK_CricketMatches_Venues_VenueID] FOREIGN KEY ([VenueID]) REFERENCES [Venues] ([VenueID]) ON DELETE CASCADE
);

-- 10. Create Battings Table (References Matches and Players)
CREATE TABLE [Battings] (
    [BattingID] int NOT NULL IDENTITY,
    [MatchID] int NOT NULL,
    [PlayerID] int NOT NULL,
    [Runs] int NOT NULL,
    [Balls] int NOT NULL,
    [Fours] int NOT NULL,
    [Sixes] int NOT NULL,
    [IsOut] bit NOT NULL,
    CONSTRAINT [PK_Battings] PRIMARY KEY ([BattingID]),
    CONSTRAINT [FK_Battings_CricketMatches_MatchID] FOREIGN KEY ([MatchID]) REFERENCES [CricketMatches] ([MatchID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Battings_Players_PlayerID] FOREIGN KEY ([PlayerID]) REFERENCES [Players] ([PlayerID]) ON DELETE CASCADE
);

-- 11. Create Bowlings Table (References Matches and Players)
CREATE TABLE [Bowlings] (
    [BowlingID] int NOT NULL IDENTITY,
    [MatchID] int NOT NULL,
    [PlayerID] int NOT NULL,
    [Overs] decimal(18,2) NOT NULL,
    [Wickets] int NOT NULL,
    [RunsGiven] int NOT NULL,
    [Maidens] int NOT NULL,
    CONSTRAINT [PK_Bowlings] PRIMARY KEY ([BowlingID]),
    CONSTRAINT [FK_Bowlings_CricketMatches_MatchID] FOREIGN KEY ([MatchID]) REFERENCES [CricketMatches] ([MatchID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Bowlings_Players_PlayerID] FOREIGN KEY ([PlayerID]) REFERENCES [Players] ([PlayerID]) ON DELETE CASCADE
);

-- 12. Create Optimization Indexes
CREATE INDEX [IX_Battings_MatchID] ON [Battings] ([MatchID]);
CREATE INDEX [IX_Battings_PlayerID] ON [Battings] ([PlayerID]);
CREATE INDEX [IX_Bowlings_MatchID] ON [Bowlings] ([MatchID]);
CREATE INDEX [IX_Bowlings_PlayerID] ON [Bowlings] ([PlayerID]);
CREATE INDEX [IX_CricketMatches_Team1ID] ON [CricketMatches] ([Team1ID]);
CREATE INDEX [IX_CricketMatches_Team2ID] ON [CricketMatches] ([Team2ID]);
CREATE INDEX [IX_CricketMatches_TournamentID] ON [CricketMatches] ([TournamentID]);
CREATE INDEX [IX_CricketMatches_VenueID] ON [CricketMatches] ([VenueID]);
CREATE INDEX [IX_CricketMatches_WinnerID] ON [CricketMatches] ([WinnerID]);
CREATE INDEX [IX_Players_TeamID] ON [Players] ([TeamID]);

COMMIT;


-- 13. View all tables (Run individually or all together)
SELECT * FROM AppUsers;
SELECT * FROM Teams;
SELECT * FROM Players;
SELECT * FROM Tournaments;
SELECT * FROM Venues;
SELECT * FROM CricketMatches;
SELECT * FROM Battings;
SELECT * FROM Bowlings;


-- 14. SELECT with JOINs (Matches Summary)
SELECT M.MatchID, T.TournamentName, T1.TeamName AS Team1, T2.TeamName AS Team2, V.VenueName AS Venue, M.MatchDate
FROM CricketMatches M
INNER JOIN Tournaments T ON M.TournamentID = T.TournamentID
INNER JOIN Teams T1 ON M.Team1ID = T1.TeamID
INNER JOIN Teams T2 ON M.Team2ID = T2.TeamID
INNER JOIN Venues V ON M.VenueID = V.VenueID;


-- 15. GROUP BY and HAVING (Find teams with more than 1 win)
SELECT T.TeamName, COUNT(M.MatchID) AS WinsCount
FROM Teams T
INNER JOIN CricketMatches M ON T.TeamID = M.WinnerID
GROUP BY T.TeamName
HAVING COUNT(M.MatchID) > 1;


-- 16. Subqueries (Players scoring above average runs)
SELECT P.Name, B.Runs, B.MatchID
FROM Battings B
INNER JOIN Players P ON B.PlayerID = P.PlayerID
WHERE B.Runs > (SELECT AVG(Runs) FROM Battings);


-------View Create
-- 13. Create View 1: Match Summary View (CLO 2 Requirement)
IF OBJECT_ID('vw_MatchSummary', 'V') IS NOT NULL
    DROP VIEW vw_MatchSummary;

EXEC('
CREATE VIEW vw_MatchSummary AS
SELECT 
    M.MatchID,
    T.TournamentName,
    T1.TeamName AS Team1,
    T2.TeamName AS Team2,
    V.VenueName AS Venue,
    M.MatchDate,
    M.MatchType,
    M.MatchStatus,
    W.TeamName AS Winner
FROM CricketMatches M
INNER JOIN Tournaments T ON M.TournamentID = T.TournamentID
INNER JOIN Teams T1 ON M.Team1ID = T1.TeamID
INNER JOIN Teams T2 ON M.Team2ID = T2.TeamID
INNER JOIN Venues V ON M.VenueID = V.VenueID
LEFT JOIN Teams W ON M.WinnerID = W.TeamID;
');


-- 14. Create View 2: Live Team Standings View
IF OBJECT_ID('vw_TeamStandings', 'V') IS NOT NULL
    DROP VIEW vw_TeamStandings;

EXEC('
CREATE VIEW vw_TeamStandings AS
SELECT 
    T.TeamName,
    T.City,
    COUNT(M.MatchID) AS MatchesWon
FROM Teams T
LEFT JOIN CricketMatches M ON T.TeamID = M.WinnerID
GROUP BY T.TeamID, T.TeamName, T.City;
');



SELECT * FROM vw_MatchSummary;
SELECT * FROM vw_TeamStandings;


