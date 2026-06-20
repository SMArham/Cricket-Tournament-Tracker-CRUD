using Microsoft.AspNetCore.Mvc;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class TeamController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public TeamController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var teams = _context.Teams.ToList();
            return View(teams);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Team team)
        {
            if (ModelState.IsValid)
            {
                _context.Teams.Add(team);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(team);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var team = _context.Teams.Find(id);

            if (team == null)
                return NotFound();

            return View(team);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Team team)
        {
            if (ModelState.IsValid)
            {
                _context.Teams.Update(team);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(team);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var team = _context.Teams.Find(id);

            if (team != null)
            {
                // Remove all matches where this team played to prevent FK constraint conflicts
                var matches = _context.CricketMatches
                    .Where(m => m.Team1ID == id || m.Team2ID == id || m.WinnerID == id)
                    .ToList();
                
                _context.CricketMatches.RemoveRange(matches);

                // Delete the team itself (associated players will cascade delete)
                _context.Teams.Remove(team);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}