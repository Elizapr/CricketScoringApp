using System.ComponentModel.DataAnnotations;

namespace CricketScoringApp.Models
{
    public class DeliveryInputViewModel : IValidatableObject
    {
        private static readonly string[] Dismissals =
        ["Bowled", "Caught", "Lbw", "RunOut", "Stumped", "HitWicket"];

        [Range(1, int.MaxValue, ErrorMessage = "Innings is required.")]
        public int InningsId { get; set; }

        [Range(0, 7, ErrorMessage = "Runs must be between 0 and 7.")]
        public int RunsScored { get; set; }
        public bool IsWide { get; set; }
        public bool IsNoBall { get; set; }
        public bool IsBye { get; set; }
        public bool IsLegBye { get; set; }
        public bool IsWicket { get; set; }

        [Required(ErrorMessage = "Select the batter on strike.")]
        public int? BatsmanId { get; set; }

        [Required(ErrorMessage = "Select the bowler.")]
        public int? BowlerId { get; set; }
        public string? DismissalType { get; set; }
        public int? DismissedPlayerId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (IsWide && IsNoBall)
                yield return new ValidationResult("A ball cannot be both a wide and a no-ball.");
            if (IsBye && IsLegBye)
                yield return new ValidationResult("A ball cannot be both a bye and a leg bye.");

            if (IsWide && (IsBye || IsLegBye))
                yield return new ValidationResult("Runs off a wide are already counted as wides.");

            if ((IsBye || IsLegBye) && RunsScored == 0)
                yield return new ValidationResult("Enter how many byes or leg byes were run.");
            if (IsWicket && !Dismissals.Contains(DismissalType))
                yield return new ValidationResult("Select how the batter got out.");
        }
    }
}