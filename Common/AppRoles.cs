using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CricketScoringApp.Common
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Scorer = "Scorer";

        public const string AdminOrScorer = Admin + "," + Scorer;
    }
}