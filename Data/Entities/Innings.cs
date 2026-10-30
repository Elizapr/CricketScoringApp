using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Data.Entities
{
    public class Innings
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public Match? Match { get; set; }
        public int InningsNumber { get; set; }   // 1 or 2
        public int? BattingTeamId { get; set; }
        public Team? BattingTeam { get; set; }
        public List<Delivery> Deliveries { get; set; } = new();
    }
}