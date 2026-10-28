using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Models
{
    public class ScorerPageViewModel
    {
        // public int InningsId { get; set; }
        // public int InningsNumber { get; set; }
        public int MatchId { get; set; }
        // public string BattingTeam { get; set; } = string.Empty;
        // public string BowlingTeam { get; set; } = string.Empty;
        public int OversLimit { get; set; }
        public List<InningsSummaryViewModel> Innings { get; set; } = new();
        public List<TeamPlayersViewModel> Teams { get; set; } = new();
        // public InningsSummaryViewModel Summary { get; set; } = new();
        // public List<PlayerOptionViewModel> Batters { get; set; } = new();
        // public List<PlayerOptionViewModel> Bowlers { get; set; } = new();
    }

    public class TeamPlayersViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PlayerOptionViewModel> Players { get; set; } = new();
    }

    public class PlayerOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}