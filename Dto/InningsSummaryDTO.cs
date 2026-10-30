using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Dto
{
    public class InningsSummaryDTO
    {
        public int InningsId { get; set; }
        public int InningsNumber { get; set; }
        public int? BattingTeamId { get; set; }
        public string BattingTeam { get; set; } = string.Empty;
        public int TotalRuns { get; set; }
        public int Wickets { get; set; }
        public int LegalBalls { get; set; }
        public bool IsComplete { get; set; }
        /**
                 * Overs: Creates a read only property that turns the number of legal balls into overs format e.g. 3.5 
                 *  LegalBalls/6: Integer division. Gives complete overs. eg.23/6 = 3
                 *  LegalBalls%6: Modulo division. Gives balls bowled in the current over. eg. 23%6 = 5
                 */
        public string Overs => $"{LegalBalls / 6}.{LegalBalls % 6}";
        public List<string> ThisOver { get; set; } = new();
        public List<int> OutPlayerIds { get; set; } = new();
    }
}