using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Batting
    {
        [Key]
        public int BattingID { get; set; }

        public int MatchID { get; set; }

        public int PlayerID { get; set; }

        public int Runs { get; set; }

        public int Balls { get; set; }

        public int Fours { get; set; }

        public int Sixes { get; set; }

        public bool IsOut { get; set; }

        public CricketMatch? Match { get; set; }

        public Player? Player { get; set; }
    }
}