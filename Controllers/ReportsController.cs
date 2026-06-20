using Microsoft.AspNetCore.Mvc;

namespace CricketTournamentTracker.Controllers
{
    public class ReportsController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}