using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CricketTournamentTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddSQLViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF OBJECT_ID('vw_MatchSummary', 'V') IS NOT NULL
                    DROP VIEW vw_MatchSummary;
            ");
            migrationBuilder.Sql(@"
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
            ");

            migrationBuilder.Sql(@"
                IF OBJECT_ID('vw_TeamStandings', 'V') IS NOT NULL
                    DROP VIEW vw_TeamStandings;
            ");
            migrationBuilder.Sql(@"
                CREATE VIEW vw_TeamStandings AS
                SELECT 
                    T.TeamName,
                    T.City,
                    COUNT(M.MatchID) AS MatchesWon
                FROM Teams T
                LEFT JOIN CricketMatches M ON T.TeamID = M.WinnerID
                GROUP BY T.TeamID, T.TeamName, T.City;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_MatchSummary;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_TeamStandings;");
        }
    }
}
