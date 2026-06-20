using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Tournament
    {
        [Key]
        public int TournamentID { get; set; }

        [Required]
        public string TournamentName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string? Season { get; set; }

        public string? Status { get; set; }

        public ICollection<CricketMatch>? Matches { get; set; }
    }
}