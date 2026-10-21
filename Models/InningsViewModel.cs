using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Models
{
    public class InningsViewModel
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public MatchViewModel? Match { get; set; }
        public int InningsNumber { get; set; }   // 1 or 2
        public int BattingTeamId { get; set; }
        public TeamViewModel? BattingTeam { get; set; }
        public List<DeliveryViewModel> Deliveries { get; set; } = new();
    }
}