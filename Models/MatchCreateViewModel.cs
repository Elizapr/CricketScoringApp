using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CricketScoringApp.Models
{
    public class MatchCreateViewModel
    {
        [Required(ErrorMessage = "Select team A")]
        [Display(Name = "Team A (Bats First)")]
        public int? TeamAId { get; set; }

        [Required(ErrorMessage = "Select team B")]
        [Display(Name = "Team B")]
        public int? TeamBId { get; set; }

        [Range(1, 50, ErrorMessage = "Overs must be between 1 and 50.")]
        [Display(Name = "Overs per Innings")]
        public int OversLimit { get; set; }

        [Required(ErrorMessage = "Enter the venue"), StringLength(100)]
        public string Venue { get; set; } = string.Empty;

        [Display(Name = "Match Date")]
        public DateTime MatchDate { get; set; } = DateTime.Today;

        // SelectListItem represent one option in HTML dropdown
        public List<SelectListItem> Teams { get; set; } = new();
    }
}