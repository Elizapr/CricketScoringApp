using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Data.Entities
{
    public class Match
    {
        public int Id { get; set; }
        public int? TeamAId { get; set; }
        public Team? TeamA { get; set; }
        public int? TeamBId { get; set; }
        public Team? TeamB { get; set; }
        public DateTime MatchDate { get; set; }
        public int OversLimit { get; set; }
        public string Venue { get; set; } = string.Empty;
        // To show the match status to public
        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
        // To track the user who scored the match
        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
        public List<Innings> Innings { get; set; } = new();
    }
}