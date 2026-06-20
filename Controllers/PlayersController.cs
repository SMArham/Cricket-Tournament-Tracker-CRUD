using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class PlayersController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public PlayersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        
        public IActionResult Index()
        {
            var players = _context.Players
                .Include(p => p.Team)
                .ToList();

            return View(players);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Teams = new SelectList(
                _context.Teams,
                "TeamID",
                "TeamName"
            );

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Player player)
        {
            if (ModelState.IsValid)
            {
                _context.Players.Add(player);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Teams = new SelectList(
                _context.Teams,
                "TeamID",
                "TeamName"
            );

            return View(player);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var player = _context.Players.Find(id);

            if (player == null)
                return NotFound();

            ViewBag.Teams = new SelectList(
                _context.Teams,
                "TeamID",
                "TeamName",
                player.TeamID
            );

            return View(player);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Player player)
        {
            if (ModelState.IsValid)
            {
                _context.Players.Update(player);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(player);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var player = _context.Players.Find(id);

            if (player != null)
            {
                _context.Players.Remove(player);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}