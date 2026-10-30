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
            .Include(i => i.BattingTeam)
            .Include(i => i.Deliveries)
            .Include(i => i.Match).ThenInclude(m => m!.Innings).ThenInclude(x => x.Deliveries)
            .Include(i => i.Match).ThenInclude(m => m!.Innings).ThenInclude(x => x.BattingTeam)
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
            var (dismissedId, dismissalType) = await ValidatePlayersAsync(innings, input);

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
                BowlerId = input.BowlerId,
                DismissalType = dismissalType,
                DismissedPlayerId = dismissedId
            };

            innings.Deliveries.Add(delivery);
            UpdateMatchStatus(innings);
            await _context.SaveChangesAsync();
            return ScoreCalculator.BuildSummary(innings);
        }

        private async Task<(int?, DismissalType?)> ValidatePlayersAsync(Innings innings, DeliveryInputDTO input)
        {
            var match = innings.Match!;
            var bowlingTeamId = innings.BattingTeamId == match.TeamAId ? match.TeamBId : match.TeamAId;

            var outIds = innings.Deliveries
                .Where(d => d.IsWicket && d.DismissedPlayerId != null)
                .Select(d => d.DismissedPlayerId!.Value)
                .ToHashSet(); // ToHashSet() gives unique values as result

            var batter = await FindPlayer(input.BatsmanId, "Select the batter on Strike.");
            CheckCanBat(batter, innings, outIds);

            var bowler = await FindPlayer(input.BowlerId, "Select the bowler.");
            if (bowler.TeamId != bowlingTeamId)
                throw new InvalidOperationException($"{bowler.Name} is not in the fielding team.");

            if (!input.IsWicket)
                return (null, null);

            if (!Enum.TryParse<DismissalType>(input.DismissalType, ignoreCase: true, out var type)
                || !Enum.IsDefined(type))
            {
                throw new InvalidOperationException("Select how the batter got out.");
            }

            // Only a run out can dismiss someone other than the batter on strike
            var dismissed = batter;
            if (type == DismissalType.RunOut && input.DismissedPlayerId is int playerId)
            {
                dismissed = await FindPlayer(playerId, "Select who is out.");
            }

            CheckCanBat(dismissed, innings, outIds);

            return (dismissed.Id, type);
        }

        private static void CheckCanBat(Player player, Innings innings, HashSet<int> outIds)
        {
            if (player.TeamId != innings.BattingTeamId)
                throw new InvalidOperationException($"{player.Name} is not batting or in the batting team.");
            if (outIds.Contains(player.Id))
                throw new InvalidOperationException($"{player.Name} is already out.");
        }

        private async Task<Player> FindPlayer(int? id, string missingMessage)
        {
            if (id == null) throw new InvalidOperationException(missingMessage);
            return await _context.Players.FindAsync(id.Value)
                ?? throw new InvalidOperationException(missingMessage);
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

        public async Task<ScorerPageDTO?> GetScorerPageAsync(int matchId)
        {
            // var innings = await LoadInnings(inningsId);
            // if (innings == null) return null;

            // var match = innings.Match!;
            // var bowlingTeamId = innings.BattingTeamId == match.TeamAId ? match.TeamBId : match.TeamAId;

            // var teamNames = await _context.Teams
            //     .AsNoTracking()
            //     .Where(t => t.Id == match.TeamAId || t.Id == match.TeamBId) 
            //     .ToDictionaryAsync(t => t.Id, t => t.Name); // This returns a dictionary of Id => Name i.e team's ID as the key and its name as the value. [1, "Team 1"], [2, "Team 2"]

            var match = await _context.Matches
                   .Include(m => m.TeamA)
                   .Include(m => m.TeamB)
                   .Include(m => m.Innings).ThenInclude(i => i.BattingTeam)
                   .Include(m => m.Innings).ThenInclude(i => i.Deliveries)
                   .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null) return null;
            var players = await _context.Players
                .AsNoTracking() // This tells EF-Core not to track the returned entities for changes in the database. Eg. For read-only queries
                .Where(p => p.TeamId == match.TeamAId || p.TeamId == match.TeamBId)
                .OrderBy(p => p.Id)
                .ToListAsync();

            return new ScorerPageDTO
            {
                // InningsId = innings.Id,
                // InningsNumber = innings.InningsNumber,
                MatchId = match.Id,
                // BattingTeam = teamNames.GetValueOrDefault(innings.BattingTeamId, string.Empty),
                // BowlingTeam = teamNames.GetValueOrDefault(bowlingTeamId, string.Empty),
                OversLimit = match.OversLimit,
                Innings = match.Innings
                    .OrderBy(i => i.InningsNumber)
                    .Select(ScoreCalculator.BuildSummary)
                    .ToList(),
                Teams = new List<TeamPlayersDTO>
                    {
                        ToTeam(match.TeamA!, players),
                        ToTeam(match.TeamB!, players)
                    }
                // Summary = ScoreCalculator.BuildSummary(innings),
                // Batters = ToOptions(players, innings.BattingTeamId),
                // Bowlers = ToOptions(players, bowlingTeamId)
            };
        }

        private static TeamPlayersDTO ToTeam(Team team, List<Player> players) => new()
        {
            Id = team.Id,
            Name = team.Name,
            Players = players
                .Where(p => p.TeamId == team.Id)
                .Select(p => new PlayerOptionDTO { Id = p.Id, Name = p.Name })
                .ToList()
        };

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

        // Creates innings 2 with the other team batting and returns its summary.
        // If innings 2 already exists, its summary is returned instead (It's safe to call twice)
        public async Task<InningsSummaryDTO> StartSecondInningsAsync(int inningsId)
        {
            var first = await LoadInnings(inningsId)
                ?? throw new InvalidOperationException("Innings not found.");

            if (first.InningsNumber != 1)
                throw new InvalidOperationException("Only the first innings can be followed by a second.");

            if (!ScoreCalculator.IsComplete(first))
                throw new InvalidOperationException("The first innings is not complete yet.");

            var match = first.Match!;
            var secondId = match.Innings.FirstOrDefault(i => i.InningsNumber == 2)?.Id;

            if (secondId == null)
            {
                var second = new Innings
                {
                    MatchId = match.Id,
                    InningsNumber = 2,
                    BattingTeamId = first.BattingTeamId == match.TeamAId ? match.TeamBId : match.TeamAId
                };

                _context.Innings.Add(second);
                await _context.SaveChangesAsync();
                secondId = second.Id;
            }

            var loaded = await LoadInnings(secondId.Value)
                ?? throw new InvalidOperationException("Innings not found.");

            return ScoreCalculator.BuildSummary(loaded);
        }

        // Deletes every ball and the second innings so the match can be scored again from zero
        public async Task<bool> ResetMatchAsync(int matchId)
        {
            var match = await _context.Matches
                .Include(m => m.Innings).ThenInclude(i => i.Deliveries)
                .FirstOrDefaultAsync(m => m.Id == matchId);
            if (match == null) return false;

            _context.Deliveries.RemoveRange(match.Innings.SelectMany(i => i.Deliveries));
            _context.Innings.RemoveRange(match.Innings.Where(i => i.InningsNumber > 1));

            match.Status = MatchStatus.Scheduled;
            await _context.SaveChangesAsync();
            return true;
        }

        // Matches for the "choose a match to score" page: live first, then newest
        public async Task<List<MatchChoiceDTO>> GetMatchChoicesAsync()
        {
            var matches = await _context.Matches
                .AsNoTracking()
                .Include(m => m.TeamA)
                .Include(m => m.TeamB)
                .ToListAsync();

            return matches
                .OrderBy(m => m.Status == MatchStatus.Live ? 0 : 1)
                .ThenByDescending(m => m.MatchDate)
                .ThenByDescending(m => m.Id)
                .Select(m => new MatchChoiceDTO
                {
                    MatchId = m.Id,
                    TeamA = m.TeamA!.Name,
                    TeamB = m.TeamB!.Name,
                    Venue = m.Venue,
                    MatchDate = m.MatchDate,
                    Status = m.Status.ToString()
                })
                .ToList();
        }
    }
}