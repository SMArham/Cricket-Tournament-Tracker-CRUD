using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Bowling
    {
        [Key]
        public int BowlingID { get; set; }

        public int MatchID { get; set; }

        public int PlayerID { get; set; }

        public decimal Overs { get; set; }

        public int Wickets { get; set; }

        public int RunsGiven { get; set; }

        public int Maidens { get; set; }

        public CricketMatch? Match { get; set; }

        public Player? Player { get; set; }
    }
}