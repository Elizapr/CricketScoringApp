using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Data.Entities;
using CricketScoringApp.Dto;

namespace CricketScoringApp.Services
{
    public class ScoreCalculator
    {
        public const int MaxWickets = 10;
        public static bool IsLegal(Delivery delivery) => !delivery.IsWide && !delivery.IsNoBall;
        public static int Runs(Innings innings) =>
            innings.Deliveries.Sum(d => d.RunsScored + (d.IsWide ? 1 : 0) + (d.IsNoBall ? 1 : 0));
        public static int Wickets(Innings innings) => innings.Deliveries.Count(d => d.IsWicket);
        public static int LegalBalls(Innings innings) => innings.Deliveries.Count(IsLegal);
        public static bool IsComplete(Innings innings)
        {
            if (Wickets(innings) >= MaxWickets) return true;
            if (LegalBalls(innings) >= innings.Match!.OversLimit * 6) return true;

            if (innings.InningsNumber == 2)
            {
                var first = innings.Match!.Innings.FirstOrDefault(i => i.InningsNumber == 1);
                if (first != null && Runs(innings) > Runs(first))
                    return true;
            }
            return false;
        }

        public static InningsSummaryDTO BuildSummary(Innings innings) => new()
        {
            InningsId = innings.Id,
            InningsNumber = innings.InningsNumber,
            BattingTeamId = innings.BattingTeamId,
            BattingTeam = innings.BattingTeam?.Name ?? string.Empty,
            TotalRuns = Runs(innings),
            Wickets = Wickets(innings),
            LegalBalls = LegalBalls(innings),
            IsComplete = IsComplete(innings),
            ThisOver = ThisOver(innings),
            OutPlayerIds = innings.Deliveries
                .Where(d => d.IsWicket && d.DismissedPlayerId != null)
                .Select(d => d.DismissedPlayerId!.Value)
                .ToList()
        };
        private static List<string> ThisOver(Innings innings)
        {
            var last = innings.Deliveries.OrderByDescending(d => d.Id).FirstOrDefault();
            if (last == null) return new List<string>();

            return innings.Deliveries
                .Where(d => d.OverNumber == last.OverNumber)
                .OrderBy(d => d.Id)
                .Select(Label)
                .ToList();
        }

        private static string Label(Delivery d)
        {
            if (d.IsWicket) return "W";
            if (d.IsWide) return d.RunsScored > 0 ? $"Wd+{d.RunsScored}" : "Wd";
            if (d.IsNoBall)
            {
                if (d.IsBye) return $"Nb+B{d.RunsScored}";
                if (d.IsLegBye) return $"Nb+Lb{d.RunsScored}";
                return d.RunsScored > 0 ? $"Nb+{d.RunsScored}" : "Nb";
            }
            if (d.IsBye) return $"B{d.RunsScored}";
            if (d.IsLegBye) return $"Lb{d.RunsScored}";
            return d.RunsScored.ToString();
        }

    }
}