using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mvc.Models;
using System.Linq;
using System.Security.Claims;

namespace mvc.Controllers
{
    [Authorize]
    public class Samochody : Controller
    {
        private readonly AppDbContext _context;

        public Samochody(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var lista = _context.Samochody
                .Where(s => s.UserId == userId)
                .ToList();

            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Samochod auto)
        {
            if (ModelState.IsValid)
            {
                auto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _context.Samochody.Add(auto);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(auto);
        }

        public IActionResult Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var auto = _context.Samochody
                .FirstOrDefault(s => s.Id == id && s.UserId == userId);

            if (auto == null) return NotFound();

            return View(auto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Samochod auto)
        {
            if (ModelState.IsValid)
            {
                _context.Samochody.Update(auto);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(auto);
        }

        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var auto = _context.Samochody
                .FirstOrDefault(s => s.Id == id && s.UserId == userId);

            if (auto != null)
            {
                _context.Samochody.Remove(auto);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}