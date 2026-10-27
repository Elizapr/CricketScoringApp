using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Dto;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CricketScoringApp.Controllers
{
    public class ScoreboardController : Controller
    {

        public IActionResult Index()
        {
            return View(Array.Empty<InningsSummaryDTO>());
        }
        // private readonly ScoringService _scoring;
        // public ScoreboardController(ScoringService scoring) => _scoring = scoring;

        // public async Task<IActionResult> Index(int id) =>
        //     View(await _scoring.GetMatchSummariesAsync(id));
    }
}