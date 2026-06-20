using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Player
    {
        [Key]
        public int PlayerID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int TeamID { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;

        public string? BattingStyle { get; set; }

        public string? BowlingStyle { get; set; }

        public string? Nationality { get; set; }

        public Team? Team { get; set; }

        public ICollection<Batting>? Battings { get; set; }

        public ICollection<Bowling>? Bowlings { get; set; }
    }
}