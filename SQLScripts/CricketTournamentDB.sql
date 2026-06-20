BEGIN TRANSACTION;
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

-- Seed Default Admin User
IF NOT EXISTS (SELECT 1 FROM [AppUsers] WHERE [Email] = 'admin@gmail.com')
BEGIN
    INSERT INTO [AppUsers] ([FullName], [Email], [PasswordHash], [Role], [CreatedAt], [IsActive])
    VALUES ('Admin', 'admin@gmail.com', 'c1c224b03cd9bc7b6a86d77f5dace40191766c485cd55dc48caf9ac873335d6f', 'Admin', GETDATE(), 1);
END

CREATE TABLE [Teams] (
    [TeamID] int NOT NULL IDENTITY,
    [TeamName] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Captain] nvarchar(max) NOT NULL,
    [CoachName] nvarchar(max) NOT NULL,
    [Founded] int NOT NULL,
    CONSTRAINT [PK_Teams] PRIMARY KEY ([TeamID])
);

CREATE TABLE [Tournaments] (
    [TournamentID] int NOT NULL IDENTITY,
    [TournamentName] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Season] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    CONSTRAINT [PK_Tournaments] PRIMARY KEY ([TournamentID])
);

CREATE TABLE [Venues] (
    [VenueID] int NOT NULL IDENTITY,
    [VenueName] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Capacity] int NOT NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueID])
);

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
GO

BEGIN TRANSACTION;

                IF OBJECT_ID('vw_MatchSummary', 'V') IS NOT NULL
                    DROP VIEW vw_MatchSummary;
            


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
            


                IF OBJECT_ID('vw_TeamStandings', 'V') IS NOT NULL
                    DROP VIEW vw_TeamStandings;
            


                CREATE VIEW vw_TeamStandings AS
                SELECT 
                    T.TeamName,
                    T.City,
                    COUNT(M.MatchID) AS MatchesWon
                FROM Teams T
                LEFT JOIN CricketMatches M ON T.TeamID = M.WinnerID
                GROUP BY T.TeamID, T.TeamName, T.City;
            

COMMIT;
GO

