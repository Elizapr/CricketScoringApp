using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Common;
using CricketScoringApp.Models;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CricketScoringApp.Controllers
{
    [Authorize(Roles = AppRoles.AdminOrScorer)]
    [AutoValidateAntiforgeryToken]
    public class MatchesController : Controller
    {
        private readonly SetupService _setup;

        public MatchesController(SetupService setup)
        {
            _setup = setup;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(await WithTeams(new MatchCreateViewModel()));
        }

        public async Task<IActionResult> Create(MatchCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var matchId = await _setup.CreateMatchAsync(
                        model.TeamAId,
                        model.TeamBId,
                        model.OversLimit,
                        model.Venue,
                        model.MatchDate
                    );
                    return RedirectToAction("Score", "Scoring", new { id = matchId });
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(await WithTeams(model));
        }

        private async Task<MatchCreateViewModel> WithTeams(MatchCreateViewModel model)
        {
            model.Teams = (await _setup.GetTeamsAsync())
                .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
                .ToList();
            return model;
        }
    }
}