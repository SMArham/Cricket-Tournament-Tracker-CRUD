using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class BattingsController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public BattingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var batting = _context.Battings
                .Include(x => x.Match)
                .Include(x => x.Player)
                .ToList();

            return View(batting);
        }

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

        [HttpPost]
        public IActionResult Create(Batting batting)
        {
            if (ModelState.IsValid)
            {
                _context.Battings.Add(batting);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(batting);
        }

        public IActionResult Delete(int id)
        {
            var batting = _context.Battings.Find(id);

            if (batting != null)
            {
                _context.Battings.Remove(batting);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}