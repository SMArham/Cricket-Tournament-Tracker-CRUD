using Microsoft.AspNetCore.Mvc;

namespace CricketTournamentTracker.Controllers
{
    public class DashboardController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}