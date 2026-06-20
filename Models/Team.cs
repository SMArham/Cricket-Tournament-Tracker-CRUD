using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Team
    {
        [Key]
        public int TeamID { get; set; }

        [Required]
        public string TeamName { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Captain { get; set; } = string.Empty;

        [Required]
        public string CoachName { get; set; } = string.Empty;

        public int Founded { get; set; }

        public ICollection<Player>? Players { get; set; }

        public ICollection<CricketMatch>? Team1Matches { get; set; }

        public ICollection<CricketMatch>? Team2Matches { get; set; }

        public ICollection<CricketMatch>? WonMatches { get; set; }
    }
}