using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Models
{
    public class MatchViewModel
    {
        public int Id { get; set; }
        public int TeamAId { get; set; }
        public TeamViewModel? TeamA { get; set; }
        public int TeamBId { get; set; }
        public TeamViewModel? TeamB { get; set; }
        public DateTime MatchDate { get; set; }
        public int OversLimit { get; set; }
        public string Venue { get; set; } = string.Empty;
        // To show the match status to public
        public MatchStatusViewModel Status { get; set; } = MatchStatusViewModel.Scheduled;
        // To track the user who scored the match
        public int? CreatedByUserId { get; set; }
        public UserViewModel? CreatedByUser { get; set; }
        public List<InningsViewModel> Innings { get; set; } = new();
    }
}