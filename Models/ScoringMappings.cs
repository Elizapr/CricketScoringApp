using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Dto;

namespace CricketScoringApp.Models
{
    public static class ScoringMappings
    {

        public static DeliveryInputDTO ToDto(this DeliveryInputViewModel vm)
        {
            return new()
            {
                InningsId = vm.InningsId,
                RunsScored = vm.RunsScored,
                IsWide = vm.IsWide,
                IsNoBall = vm.IsNoBall,
                IsBye = vm.IsBye,
                IsLegBye = vm.IsLegBye,
                IsWicket = vm.IsWicket,
                BatsmanId = vm.BatsmanId,
                BowlerId = vm.BowlerId
            };
        }


        public static InningsSummaryViewModel ToViewModel(this InningsSummaryDTO dto)
        {
            return new()
            {
                InningsId = dto.InningsId,
                InningsNumber = dto.InningsNumber,
                BattingTeamId = dto.BattingTeamId,
                BattingTeam = dto.BattingTeam,
                TotalRuns = dto.TotalRuns,
                Wickets = dto.Wickets,
                LegalBalls = dto.LegalBalls,
                IsComplete = dto.IsComplete,
                ThisOver = dto.ThisOver
            };
        }

        public static TeamPlayersViewModel ToViewModel(this TeamPlayersDTO dto)
        {
            return new TeamPlayersViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Players = dto.Players
                    .Select(p => new PlayerOptionViewModel { Id = p.Id, Name = p.Name })
                    .ToList()
            };
        }

        public static ScorerPageViewModel ToViewModel(this ScorerPageDTO dto) => new()
        {
            // InningsId = dto.InningsId,
            // InningsNumber = dto.InningsNumber,
            MatchId = dto.MatchId,
            // BattingTeam = dto.BattingTeam,
            // BowlingTeam = dto.BowlingTeam,
            OversLimit = dto.OversLimit,
            Innings = dto.Innings.Select(i => i.ToViewModel()).ToList(),
            Teams = dto.Teams.Select(t => t.ToViewModel()).ToList()
            // Summary = dto.Summary.ToViewModel(),
            // Batters = dto.Batters.Select(p => new PlayerOptionViewModel { Id = p.Id, Name = p.Name }).ToList(),
            // Bowlers = dto.Bowlers.Select(p => new PlayerOptionViewModel { Id = p.Id, Name = p.Name }).ToList()
        };
    }
}