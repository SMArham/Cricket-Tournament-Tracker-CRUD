using Microsoft.EntityFrameworkCore;
using CricketTournamentTracker.Models;

namespace CricketTournamentTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AppUser> AppUsers { get; set; }

        public DbSet<Team> Teams { get; set; }

        public DbSet<Player> Players { get; set; }

        public DbSet<Tournament> Tournaments { get; set; }

        public DbSet<Venue> Venues { get; set; }

        public DbSet<CricketMatch> CricketMatches { get; set; }

        public DbSet<Batting> Battings { get; set; }

        public DbSet<Bowling> Bowlings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AppUser>()
    .HasKey(x => x.UserID);

            modelBuilder.Entity<CricketMatch>()
                .HasOne(m => m.Team1)
                .WithMany(t => t.Team1Matches)
                .HasForeignKey(m => m.Team1ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CricketMatch>()
                .HasOne(m => m.Team2)
                .WithMany(t => t.Team2Matches)
                .HasForeignKey(m => m.Team2ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CricketMatch>()
                .HasOne(m => m.Winner)
                .WithMany(t => t.WonMatches)
                .HasForeignKey(m => m.WinnerID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}