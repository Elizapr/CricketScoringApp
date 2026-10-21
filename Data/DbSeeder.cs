using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Data.Entities;

namespace CricketScoringApp.Data
{
    public class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Teams.Any()) return;   // only seeds an empty database

            var teamA = new Team { Name = "Team A" };
            var teamB = new Team { Name = "Team B" };

            for (var i = 1; i <= 11; i++)
            {
                teamA.Players.Add(new Player { Name = $"A Player {i}" });
                teamB.Players.Add(new Player { Name = $"B Player {i}" });
            }

            context.Teams.AddRange(teamA, teamB);
            context.SaveChanges();

            var match = new Match
            {
                TeamAId = teamA.Id,
                TeamBId = teamB.Id,
                MatchDate = DateTime.Today,
                OversLimit = 5,
                Venue = "Test Ground",
                Status = MatchStatus.Live
            };
            match.Innings.Add(new Innings { InningsNumber = 1, BattingTeamId = teamA.Id });

            context.Matches.Add(match);
            context.SaveChanges();
        }
    }
}