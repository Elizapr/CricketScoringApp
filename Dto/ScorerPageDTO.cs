using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Dto
{
    public class ScorerPageDTO
    {
        public int InningsId { get; set; }
        public int InningsNumber { get; set; }
        public int MatchId { get; set; }
        public string BattingTeam { get; set; } = string.Empty;
        public string BowlingTeam { get; set; } = string.Empty;
        public int OversLimit { get; set; }
        public InningsSummaryDTO Summary { get; set; } = new();
        public List<PlayerOptionDTO> Batters { get; set; } = new();
        public List<PlayerOptionDTO> Bowlers { get; set; } = new();
    }

    public class PlayerOptionDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

    }
}