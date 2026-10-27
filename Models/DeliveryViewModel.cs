using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Models
{
    public class DeliveryViewModel
    {
        public int Id { get; set; }
        public int InningsId { get; set; }
        public InningsViewModel? Innings { get; set; }
        public int OverNumber { get; set; }
        public int BallNumber { get; set; }
        public int RunsScored { get; set; }
        public bool IsWide { get; set; }
        public bool IsNoBall { get; set; }
        public bool IsBye { get; set; }
        public bool IsLegBye { get; set; }
        public bool IsWicket { get; set; }
        public int? BatsmanId { get; set; }
        public PlayerViewModel? Batsman { get; set; }
        public int? BowlerId { get; set; }
        public PlayerViewModel? Bowler { get; set; }

    }
}