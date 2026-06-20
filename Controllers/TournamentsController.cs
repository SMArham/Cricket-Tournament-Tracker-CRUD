using Microsoft.AspNetCore.Mvc;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class TournamentsController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public TournamentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var tournaments = _context.Tournaments.ToList();
            return View(tournaments);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Tournament tournament)
        {
            if (ModelState.IsValid)
            {
                _context.Tournaments.Add(tournament);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(tournament);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var tournament = _context.Tournaments.Find(id);

            if (tournament == null)
                return NotFound();

            return View(tournament);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Tournament tournament)
        {
            if (ModelState.IsValid)
            {
                _context.Tournaments.Update(tournament);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(tournament);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var tournament = _context.Tournaments.Find(id);

            if (tournament != null)
            {
                _context.Tournaments.Remove(tournament);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}