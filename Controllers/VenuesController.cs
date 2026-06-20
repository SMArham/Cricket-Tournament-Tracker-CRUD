using Microsoft.AspNetCore.Mvc;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class VenuesController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public VenuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var venues = _context.Venues.ToList();
            return View(venues);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Venue venue)
        {
            if (ModelState.IsValid)
            {
                _context.Venues.Add(venue);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(venue);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var venue = _context.Venues.Find(id);

            if (venue == null)
                return NotFound();

            return View(venue);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Venue venue)
        {
            if (ModelState.IsValid)
            {
                _context.Venues.Update(venue);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(venue);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var venue = _context.Venues.Find(id);

            if (venue != null)
            {
                _context.Venues.Remove(venue);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}