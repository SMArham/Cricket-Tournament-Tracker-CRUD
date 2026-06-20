using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class BowlingsController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public BowlingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var bowling = _context.Bowlings
                .Include(x => x.Match)
                .Include(x => x.Player)
                .ToList();

            return View(bowling);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Matches =
                new SelectList(_context.CricketMatches,
                "MatchID",
                "MatchID");

            ViewBag.Players =
                new SelectList(_context.Players,
                "PlayerID",
                "Name");

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Bowling bowling)
        {
            if (ModelState.IsValid)
            {
                _context.Bowlings.Add(bowling);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(bowling);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var bowling = _context.Bowlings.Find(id);

            if (bowling != null)
            {
                _context.Bowlings.Remove(bowling);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}