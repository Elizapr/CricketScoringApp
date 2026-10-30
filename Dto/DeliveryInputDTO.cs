using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Dto
{
    public class DeliveryInputDTO
    {
        public int InningsId { get; set; }
        public int RunsScored { get; set; }
        public bool IsWide { get; set; }
        public bool IsNoBall { get; set; }
        public bool IsBye { get; set; }
        public bool IsLegBye { get; set; }
        public bool IsWicket { get; set; }
        public int? BatsmanId { get; set; }
        public int? BowlerId { get; set; }
        public string? DismissalType { get; set; }
        public int? DismissedPlayerId { get; set; }
    }
}