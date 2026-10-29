using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Data.Entities
{
    public class Delivery
    {
        public int Id { get; set; }
        public int InningsId { get; set; }
        public Innings? Innings { get; set; }
        public int OverNumber { get; set; }
        public int BallNumber { get; set; }
        public int RunsScored { get; set; }
        public bool IsWide { get; set; }
        public bool IsNoBall { get; set; }
        public bool IsBye { get; set; }
        public bool IsLegBye { get; set; }
        public bool IsWicket { get; set; }
        public int? BatsmanId { get; set; }
        public Player? Batsman { get; set; }
        public int? BowlerId { get; set; }
        public Player? Bowler { get; set; }
        public DismissalType? DismissalType { get; set; }
        public int? DismissalPlayerId { get; set; }
        public Player? DismissalPlayer { get; set; }

    }
}