using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CricketScoringApp.Dto;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CricketScoringApp.Controllers
{
    [Authorize]
    public class ScoringController : Controller
    {
        private readonly ScoringService _scoring;
        public ScoringController(ScoringService scoring)
        {
            _scoring = scoring;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RecordDelivery(DeliveryInput input)
        {
            try
            {
                return Json(await _scoring.RecordDelivery(input));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UndoDelivery(int inningsId)
        {
            try
            {
                return Json(await _scoring.UndoLastDeliveryAsync(inningsId));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}