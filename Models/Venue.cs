using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CricketTournamentTracker.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public ICollection<CricketMatch>? Matches { get; set; }
    }
}