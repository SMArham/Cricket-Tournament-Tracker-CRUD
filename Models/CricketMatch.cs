using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class CricketMatch
    {
        [Key]
        public int MatchID { get; set; }

        public int TournamentID { get; set; }

        public int Team1ID { get; set; }

        public int Team2ID { get; set; }

        public int VenueID { get; set; }

        public DateTime MatchDate { get; set; }

        public int? WinnerID { get; set; }

        public string? MatchType { get; set; }

        public string? MatchStatus { get; set; }

        // Navigation Properties
        public Tournament? Tournament { get; set; }

        public Team? Team1 { get; set; }

        public Team? Team2 { get; set; }

        public Team? Winner { get; set; }

        public Venue? Venue { get; set; }

        public ICollection<Batting>? Battings { get; set; }

        public ICollection<Bowling>? Bowlings { get; set; }
    }
}