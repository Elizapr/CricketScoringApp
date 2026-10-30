using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Data;
using CricketScoringApp.Data.Entities;
using CricketScoringApp.Dto;
using Microsoft.EntityFrameworkCore;

namespace CricketScoringApp.Services
{
    public class SetupService
    {
        private readonly AppDbContext _context;
        public SetupService(AppDbContext context)
        {
            _context = context;
        }

        private static TeamPlayersDTO ToDto(Team team) => new()
        {
            Id = team.Id,
            Name = team.Name,
            Players = team.Players.Select(p => new PlayerOptionDTO { Id = p.Id, Name = p.Name }).ToList()
        };


        public async Task<List<TeamPlayersDTO>> GetTeamsAsync()
        {
            var taams = await _context.Teams
                .AsNoTracking()
                .Include(t => t.Players)
                .OrderBy(t => t.Name)
                .ToListAsync();
            return taams.Select(ToDto).ToList();
        }

        public async Task<TeamPlayersDTO?> GetTeamAsync(int teamId)
        {
            var team = await _context.Teams
                .AsNoTracking()
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.Id == teamId);
            return team == null ? null : ToDto(team);
        }

        public async Task AddTeamAsync(string? name)
        {
            Console.WriteLine(name);
            name = (name ?? string.Empty).Trim();
            if (name.Length == 0 || name.Length > 50)
            {
                throw new InvalidOperationException("Enter a team name (upto 50 characters).");
            }
            if (await _context.Teams.AnyAsync(t => t.Name.ToLower() == name.ToLower()))
                throw new InvalidOperationException($"A team {name} already exists.");
            _context.Teams.Add(new Team { Name = name });
            await _context.SaveChangesAsync();
        }

        public async Task AddPlayersAsync(int teamId, string? names)
        {
            if (!await _context.Teams.AnyAsync(t => t.Id == teamId))
                throw new InvalidOperationException("Team not found.");

            var newNames = (names ?? string.Empty)
                .Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(n => n.Length <= 50)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (newNames.Count == 0)
                throw new InvalidOperationException("Enter at least one player name (up to 50 characters each).");

            var existing = await _context.Players
                .Where(p => p.TeamId == teamId)
                .Select(p => p.Name.ToLower())
                .ToListAsync();

            foreach (var name in newNames)
                if (!existing.Contains(name.ToLower()))
                {
                    _context.Players.Add(new Player { Name = name, TeamId = teamId });
                }

            await _context.SaveChangesAsync();
        }

        public async Task RemovePlayerAsync(int playerId)
        {
            var player = await _context.Players.FindAsync(playerId)
                ?? throw new InvalidOperationException("Player not found.");
            try
            {
                _context.Players.Remove(player);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException($"{player.Name} player has been used in a match.");
            }
        }

        public async Task<int> CreateMatchAsync(int? teamAId, int? teamBId, int oversLimit, string venue, DateTime matchDate)
        {
            if (teamAId == teamBId)
                throw new InvalidOperationException("Choose two different teams.");
            foreach (var teamId in new[] { teamAId, teamBId })
            {
                var team = await _context.Teams.FindAsync(teamId)
                    ?? throw new InvalidOperationException("Team not found.");
                if (!await _context.Players.AnyAsync(p => p.TeamId == teamId))
                    throw new InvalidOperationException($"Team {team.Name} has no players yet.");
            }

            var match = new Match
            {
                TeamAId = teamAId,
                TeamBId = teamBId,
                OversLimit = oversLimit,
                Venue = venue.Trim(),
                MatchDate = matchDate,
                Status = MatchStatus.Scheduled
            };

            match.Innings.Add(new Innings { InningsNumber = 1, BattingTeamId = teamAId });
            _context.Matches.Add(match);
            await _context.SaveChangesAsync();
            return match.Id;

        }
    }
}