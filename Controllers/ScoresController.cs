using Microsoft.AspNetCore.Mvc;

namespace CricketTournamentTracker.Controllers
{
    public class ScoresController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}