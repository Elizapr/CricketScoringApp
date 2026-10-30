using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Models
{
    public class InningsSummaryViewModel
    {
        public int InningsId { get; set; }
        public int InningsNumber { get; set; }
        public int? BattingTeamId { get; set; }
        public string BattingTeam { get; set; } = string.Empty;
        public int TotalRuns { get; set; }
        public int Wickets { get; set; }
        public int LegalBalls { get; set; }
        public bool IsComplete { get; set; }
        public List<string> ThisOver { get; set; } = new();
        /**
         * Overs: Creates a read only property that turns the number of legal balls into overs format e.g. 3.5 
         *  LegalBalls/6: Integer division. Gives complete overs. eg.23/6 = 3
         *  LegalBalls%6: Modulo division. Gives balls bowled in the current over. eg. 23%6 = 5
         */
        public string Overs => $"{LegalBalls / 6}.{LegalBalls % 6}";
        /**
         * RunRate: Calculates the team's current scoring speed in runs per over 
         * eg: TotalRuns = 45; LegalBalls = 30; Calculation = 9 i.e. (45*6)/30 = 9.0000 before rounding
         */
        public double RunRate => LegalBalls == 0 ? 0 : Math.Round(TotalRuns * 6.0 / LegalBalls, 2);
        public List<int> OutPlayerIds { get; set; } = new();
    }
}