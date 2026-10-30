using CricketScoringApp.Common;
using CricketScoringApp.Dto;
using CricketScoringApp.Models;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CricketScoringApp.Controllers
{
    [Authorize(Roles = AppRoles.AdminOrScorer)]
    public class ScoringController : Controller
    {
        private readonly ScoringService _scoring;
        public ScoringController(ScoringService scoring)
        {
            _scoring = scoring;
        }

        // /Scoring/Score/1
        [HttpGet]
        public async Task<IActionResult> Score(int? id)
        {
            if (id == null)
            {
                var matches = (await _scoring.GetMatchChoicesAsync()).Select(m => m.ToViewModel()).ToList();
                return View("Select", matches);
            }
            var page = await _scoring.GetScorerPageAsync(id.Value);
            if (page == null) return NotFound();
            if (page.Innings.Count == 0) return NotFound("This match has no innings yet.");

            return View(page.ToViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> StartSecondInnings(int inningsId)
        {
            try { return Json((await _scoring.StartSecondInningsAsync(inningsId)).ToViewModel()); }
            catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> RecordDelivery([FromBody] DeliveryInputViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var message = ModelState.Values
                    .SelectMany(v => v.Errors) // Combines error collections from all propoerties into one sequence
                    .Select(e => e.ErrorMessage) // extreacts the error messages
                    .FirstOrDefault(); // gets the first error message, or null if none exists.
                return BadRequest(new { error = message ?? "Invalid delivery." });
            }

            try
            {
                var summary = await _scoring.RecordDeliveryAsync(model.ToDto());
                return Json(summary.ToViewModel());
            }
            catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> Undo(int inningsId)
        {
            try { return Json((await _scoring.UndoLastDeliveryAsync(inningsId)).ToViewModel()); }
            catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> ResetMatch(int matchId) =>
            await _scoring.ResetMatchAsync(matchId)
                ? RedirectToAction(nameof(Score), new { id = matchId })
                : NotFound();

        // public IActionResult Index()
        // {
        //     return View();
        // }

        // [HttpPost]
        // public async Task<IActionResult> RecordDelivery(DeliveryInputDTO input)
        // {
        //     try
        //     {
        //         return Json(await _scoring.RecordDelivery(input));
        //     }
        //     catch (InvalidOperationException ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }

        // [HttpPost]
        // public async Task<IActionResult> UndoDelivery(int inningsId)
        // {
        //     try
        //     {
        //         return Json(await _scoring.UndoLastDeliveryAsync(inningsId));
        //     }
        //     catch (InvalidOperationException ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }


    }
}