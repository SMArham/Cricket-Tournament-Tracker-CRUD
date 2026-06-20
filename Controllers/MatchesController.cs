using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class MatchesController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public MatchesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var matches = _context.CricketMatches
                .Include(m => m.Tournament)
                .Include(m => m.Team1)
                .Include(m => m.Team2)
                .Include(m => m.Venue)
                .Include(m => m.Winner)
                .ToList();

            return View(matches);
        }

        // CREATE GET
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(CricketMatch match)
        {
            if (ModelState.IsValid)
            {
                _context.CricketMatches.Add(match);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            LoadDropdowns();
            return View(match);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var match = _context.CricketMatches.Find(id);

            if (match == null)
                return NotFound();

            LoadDropdowns();

            return View(match);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(CricketMatch match)
        {
            if (ModelState.IsValid)
            {
                _context.CricketMatches.Update(match);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            LoadDropdowns();
            return View(match);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var match = _context.CricketMatches.Find(id);

            if (match != null)
            {
                _context.CricketMatches.Remove(match);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        private void LoadDropdowns()
        {
            ViewBag.Tournaments =
                new SelectList(_context.Tournaments,
                "TournamentID",
                "TournamentName");

            ViewBag.Teams =
                new SelectList(_context.Teams,
                "TeamID",
                "TeamName");

            ViewBag.Venues =
                new SelectList(_context.Venues,
                "VenueID",
                "VenueName");
        }
    }
}