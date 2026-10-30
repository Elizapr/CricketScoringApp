using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Dto
{
    public class MatchChoiceDTO
    {
        public int MatchId { get; set; }
        public string TeamA { get; set; } = string.Empty;
        public string TeamB { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime MatchDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}