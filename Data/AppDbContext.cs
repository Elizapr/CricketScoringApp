using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Common;
using CricketScoringApp.Data.Entities;
using CricketScoringApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CricketScoringApp.Data
{
    public class AppDbContext : DbContext
    {
        private const string DatabaseFileName = "cricketScoringDb.db";

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Innings> Innings { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var dbPath = FileSystemHelper.GetDatabasePath(Directory.GetCurrentDirectory(), DatabaseFileName);
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<Account>().HasIndex(a => a.Email).IsUnique();
            modelBuilder.Entity<Account>().Property(a => a.Role).HasMaxLength(20)
                            .HasDefaultValue("Scorer");
            modelBuilder.Entity<Match>(entity =>
            {
                // Two foreign keys in Match
                entity.HasOne(m => m.TeamA).WithMany().HasForeignKey(m => m.TeamAId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.TeamB).WithMany().HasForeignKey(m => m.TeamBId).OnDelete(DeleteBehavior.Restrict);
                // Deleting the use keeps their matches, just clears the creator
                entity.HasOne(m => m.CreatedByUser).WithMany().HasForeignKey(m => m.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
                // Store the status as a readable string eg: Live/Scheduled/Completed rather than 0/1/2
                entity.Property(m => m.Status).HasConversion<string>();
            });

            modelBuilder.Entity<Innings>(entity =>
            {
                entity.HasOne(i => i.BattingTeam).WithMany().HasForeignKey(i => i.BattingTeamId).OnDelete(DeleteBehavior.Restrict);
                // A match can only have one innings 1 and one innings 2
                entity.HasIndex(i => new { i.MatchId, i.InningsNumber }).IsUnique();
            });

            modelBuilder.Entity<Delivery>(entity =>
            {
                // Delivery has three foreign keys to Player
                entity.HasOne(d => d.Batsman).WithMany().HasForeignKey(d => d.BatsmanId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.Bowler).WithMany().HasForeignKey(d => d.BowlerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.DismissedPlayer).WithMany().HasForeignKey(d => d.DismissedPlayerId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(d => d.DismissalType).HasConversion<string>(); // Store the type as a readable string eg: Bowled/Caught/Lbw etc
            });
        }

    }
}