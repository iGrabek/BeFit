using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace BeFit.Controllers
{
    [Authorize]
    public class CwiczeniaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CwiczeniaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Cwiczenia.Include(c => c.SesjaTreningowa).Include(c => c.TypCwiczenia);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cwiczenie = await _context.Cwiczenia
                .Include(c => c.SesjaTreningowa)
                .Include(c => c.TypCwiczenia)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cwiczenie == null)
            {
                return NotFound();
            }

            return View(cwiczenie);
        }

        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewData["TypCwiczeniaId"] = new SelectList(_context.TypyCwiczen, "Id", "Nazwa");

            var mojeSesje = _context.SesjeTreningowe
                .Where(s => s.UzytkownikId == userId)
                .Select(s => new
                {
                    Id = s.Id,
                    Description = s.Data.ToShortDateString() + " - " + (s.Opis ?? "Brak opisu")
                })
                .ToList();

            if (!mojeSesje.Any())
            {
                TempData["Error"] = "Najpierw musisz utworzyć sesję treningową!";
                return RedirectToAction("Create", "SesjeTreningowe");
            }

            ViewData["SesjaTreningowaId"] = new SelectList(mojeSesje, "Id", "Description");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IloscPowtorzen,Waga,SesjaTreningowaId,TypCwiczeniaId")] Cwiczenie cwiczenie)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sesja = await _context.SesjeTreningowe.FindAsync(cwiczenie.SesjaTreningowaId);

            if (sesja == null || sesja.UzytkownikId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                _context.Add(cwiczenie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["TypCwiczeniaId"] = new SelectList(_context.TypyCwiczen, "Id", "Nazwa", cwiczenie.TypCwiczeniaId);

            var mojeSesje = _context.SesjeTreningowe
                .Where(s => s.UzytkownikId == userId)
                .Select(s => new
                {
                    Id = s.Id,
                    Description = s.Data.ToShortDateString() + " - " + (s.Opis ?? "Brak opisu")
                })
                .ToList();

            ViewData["SesjaTreningowaId"] = new SelectList(mojeSesje, "Id", "Description", cwiczenie.SesjaTreningowaId);

            return View(cwiczenie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cwiczenie = await _context.Cwiczenia.FindAsync(id);
            if (cwiczenie == null)
            {
                return NotFound();
            }
            ViewData["SesjaTreningowaId"] = new SelectList(_context.SesjeTreningowe, "Id", "Id", cwiczenie.SesjaTreningowaId);
            ViewData["TypCwiczeniaId"] = new SelectList(_context.TypyCwiczen, "Id", "Nazwa", cwiczenie.TypCwiczeniaId);
            return View(cwiczenie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IloscPowtorzen,Waga,SesjaTreningowaId,TypCwiczeniaId")] Cwiczenie cwiczenie)
        {
            if (id != cwiczenie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cwiczenie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CwiczenieExists(cwiczenie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SesjaTreningowaId"] = new SelectList(_context.SesjeTreningowe, "Id", "Id", cwiczenie.SesjaTreningowaId);
            ViewData["TypCwiczeniaId"] = new SelectList(_context.TypyCwiczen, "Id", "Nazwa", cwiczenie.TypCwiczeniaId);
            return View(cwiczenie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cwiczenie = await _context.Cwiczenia
                .Include(c => c.SesjaTreningowa)
                .Include(c => c.TypCwiczenia)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cwiczenie == null)
            {
                return NotFound();
            }

            return View(cwiczenie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cwiczenie = await _context.Cwiczenia.FindAsync(id);
            if (cwiczenie != null)
            {
                _context.Cwiczenia.Remove(cwiczenie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CwiczenieExists(int id)
        {
            return _context.Cwiczenia.Any(e => e.Id == id);
        }
    }
}
