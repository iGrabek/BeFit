using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Linq; // To jest kluczowe dla Sum, Average, Max

namespace BeFit.Controllers
{
    [Authorize]
    public class StatystykiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatystykiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dataGraniczna = DateTime.Now.AddDays(-28);

            if (userId == null) return NotFound();

            var statystyki = await _context.Cwiczenia
                .Include(c => c.SesjaTreningowa)
                .Include(c => c.TypCwiczenia)
                .Where(c => c.SesjaTreningowa.UzytkownikId == userId)
                .Where(c => c.SesjaTreningowa.Data >= dataGraniczna)
                .GroupBy(c => c.TypCwiczenia.Nazwa)
                .Select(g => new StatystykaViewModel
                {
                    NazwaCwiczenia = g.Key,
                    IloscWykonan = g.Count(),
                    LacznaIloscPowtorzen = g.Sum(x => x.LiczbaSerii * x.IloscPowtorzen),
                    SredniCiezar = g.Any() ? Math.Round(g.Average(x => x.Waga), 1) : 0,
                    MaxCiezar = g.Any() ? g.Max(x => x.Waga) : 0
                })
                .ToListAsync();

            return View(statystyki);
        }
    }
}