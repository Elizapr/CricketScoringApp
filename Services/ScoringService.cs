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
    public class ScoringService
    {
        private readonly AppDbContext _context;
        public ScoringService(AppDbContext context)
        {
            _context = context;
        }

        private Task<Innings?> LoadInnings(int inningsId)
        {
            return _context.Innings
            .Include(i => i.Match)
            .Include(i => i.BattingTeam)
            .Include(i => i.Deliveries)
            .FirstOrDefaultAsync(i => i.Id == inningsId);
        }

        public async Task<InningsSummaryDTO?> RecordDeliveryAsync(DeliveryInputDTO input)
        {
            var innings = await LoadInnings(input.InningsId)
                                    ?? throw new InvalidOperationException("Innings not found.");
            if (ScoreCalculator.IsComplete(innings))
            {
                throw new InvalidOperationException("Innings is already complete.");
            }
            var legalBalls = ScoreCalculator.LegalBalls(innings);

            var delivery = new Delivery
            {
                InningsId = innings.Id,
                OverNumber = legalBalls / 6,
                BallNumber = legalBalls % 6,
                RunsScored = input.RunsScored,
                IsWide = input.IsWide,
                IsNoBall = input.IsNoBall,
                IsBye = input.IsBye,
                IsLegBye = input.IsLegBye,
                IsWicket = input.IsWicket,
                BatsmanId = input.BatsmanId,
                BowlerId = input.BowlerId
            };

            innings.Deliveries.Add(delivery);
            UpdateMatchStatus(innings);
            await _context.SaveChangesAsync();
            return ScoreCalculator.BuildSummary(innings);
        }

        public async Task<InningsSummaryDTO?> UndoLastDeliveryAsync(int inningsId)
        {
            var innings = await LoadInnings(inningsId)
                ?? throw new InvalidOperationException("Innings not found.");

            var last = innings.Deliveries.OrderByDescending(d => d.Id).FirstOrDefault()
                ?? throw new InvalidOperationException("No deliveries to undo.");

            innings.Deliveries.Remove(last);
            _context.Deliveries.Remove(last);
            UpdateMatchStatus(innings);
            await _context.SaveChangesAsync();

            return ScoreCalculator.BuildSummary(innings);
        }

        public async Task<ScorerPageDTO?> GetScorerPageAsync(int inningsId)
        {
            var innings = await LoadInnings(inningsId);
            if (innings == null) return null;

            var match = innings.Match!;
            var bowlingTeamId = innings.BattingTeamId == match.TeamAId ? match.TeamBId : match.TeamAId;

            var teamNames = await _context.Teams
                .AsNoTracking()
                .Where(t => t.Id == match.TeamAId || t.Id == match.TeamBId) // This tells EF-Core not to track the returned entities for changes in the database. Eg. For read-only queries
                .ToDictionaryAsync(t => t.Id, t => t.Name); // This returns a dictionary of Id => Name i.e team's ID as the key and its name as the value. [1, "Team 1"], [2, "Team 2"]

            var players = await _context.Players
                .AsNoTracking()
                .Where(p => p.TeamId == match.TeamAId || p.TeamId == match.TeamBId)
                .OrderBy(p => p.Id)
                .ToListAsync();

            return new ScorerPageDTO
            {
                InningsId = innings.Id,
                InningsNumber = innings.InningsNumber,
                MatchId = match.Id,
                BattingTeam = teamNames.GetValueOrDefault(innings.BattingTeamId, string.Empty),
                BowlingTeam = teamNames.GetValueOrDefault(bowlingTeamId, string.Empty),
                OversLimit = match.OversLimit,
                Summary = ScoreCalculator.BuildSummary(innings),
                Batters = ToOptions(players, innings.BattingTeamId),
                Bowlers = ToOptions(players, bowlingTeamId)
            };
        }
        // Keeps Match.Status in step so the public list can show Live and Completed
        private static void UpdateMatchStatus(Innings innings)
        {
            var matchFinished = innings.InningsNumber == 2 && ScoreCalculator.IsComplete(innings);
            innings.Match!.Status = matchFinished ? MatchStatus.Completed : MatchStatus.Live;
        }

        private static List<PlayerOptionDTO> ToOptions(List<Player> players, int teamId)
        {
            return players.Where(p => p.TeamId == teamId)
              .Select(p => new PlayerOptionDTO { Id = p.Id, Name = p.Name })
              .ToList();
        }
    }
}