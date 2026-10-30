using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Common;
using CricketScoringApp.Models;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CricketScoringApp.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    [AutoValidateAntiforgeryToken]
    public class TeamsController : Controller
    {
        private readonly SetupService _setup;
        public TeamsController(SetupService setup)
        {
            _setup = setup;
        }

        public async Task<IActionResult> Index()
        {
            return View((await _setup.GetTeamsAsync()).Select(t => t.ToViewModel()).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm(Name = "name")] string? name)
        {
            try
            {
                await _setup.AddTeamAsync(name);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // Teams/Players/{id}
        public async Task<IActionResult> Players(int id)
        {
            var team = await _setup.GetTeamAsync(id);
            return team == null ? NotFound() : View(team.ToViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddPlayers(int teamId, string? names)
        {
            try
            {
                await _setup.AddPlayersAsync(teamId, names);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Players), new { id = teamId });
        }

        [HttpPost]
        public async Task<IActionResult> RemovePlayer(int teamId, int playerId)
        {
            try
            {
                await _setup.RemovePlayerAsync(playerId);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Players), new { id = teamId });

        }
    }
}