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

        public async Task<InningsSummaryDTO?> RecordDelivery(DeliveryInputDTO input)
        {
            var innings = await LoadInnings(input.InningsId) ?? throw new InvalidOperationException("Innings not found.");
            if (IsInningsComplete(innings))
            {
                throw new InvalidOperationException("Innings is already complete.");
            }
            var legalBalls = innings.Deliveries.Count(d => !d.IsWide && !d.IsNoBall);

            var delivery = new Delivery
            {
                InningsId = innings.Id,
                OverNumber = legalBalls / 6,
                BallNumber = legalBalls % 6,
                RunsScored = input.RunsScored,
                IsWide = input.IsWide,
                IsNoBall = input.IsNoBall,
                BatsmanId = input.BatsmanId,
                BowlerId = input.BowlerId
            };

            innings.Deliveries.Add(delivery);
            await _context.SaveChangesAsync();
            return BuildInningsSummary(innings);
        }

        private static InningsSummaryDTO? BuildInningsSummary(Innings innings)
        {
            return new InningsSummaryDTO
            {
                InningsId = innings.Id,
                BattingTeam = innings.BattingTeam?.Name ?? string.Empty,
                TotalRuns = innings.Deliveries.Sum(d => d.RunsScored
                                + (d.IsWide ? 1 : 0) + (d.IsNoBall ? 1 : 0)),
                Wickets = innings.Deliveries.Count(d => d.IsWicket),
                LegalBalls = innings.Deliveries.Count(d => !d.IsWide && !d.IsNoBall),
                IsComplete = IsInningsComplete(innings),
            };
        }

        private static bool IsInningsComplete(Innings innings)
        {
            var wickets = innings.Deliveries.Count(d => d.IsWicket);
            var legalBalls = innings.Deliveries.Count(d => !d.IsWide && !d.IsNoBall);
            return wickets >= 10 || legalBalls >= innings.Match!.OversLimit * 6;
        }

        public async Task<InningsSummaryDTO?> UndoLastDeliveryAsync(int inningsId)
        {
            var innings = await LoadInnings(inningsId)
                ?? throw new InvalidOperationException("Innings not found.");

            var last = innings.Deliveries.OrderByDescending(d => d.Id).FirstOrDefault()
                ?? throw new InvalidOperationException("No deliveries to undo.");

            innings.Deliveries.Remove(last);
            _context.Deliveries.Remove(last);
            await _context.SaveChangesAsync();

            return BuildInningsSummary(innings);
        }

        public async Task<List<InningsSummaryDTO?>> GetMatchSummariesAsync(int matchId)
        {
            var inningsList = await _context.Innings
            .Include(i => i.Match)
            .Include(i => i.BattingTeam)
            .Include(i => i.Deliveries)
            .Where(i => i.MatchId == matchId)
            .ToListAsync();

            return inningsList.Select(BuildInningsSummary).ToList();
        }
    }
}