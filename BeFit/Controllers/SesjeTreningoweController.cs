using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class SesjeTreningoweController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SesjeTreningoweController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sesje = await _context.SesjeTreningowe
                .Where(s => s.UzytkownikId == userId)
                .ToListAsync();

            return View(sesje);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sesjaTreningowa = await _context.SesjeTreningowe
                .Include(s => s.Uzytkownik)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sesjaTreningowa == null)
            {
                return NotFound();
            }

            return View(sesjaTreningowa);
        }

        public IActionResult Create()
        {
            ViewData["UzytkownikId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Data,Opis")] SesjaTreningowa sesjaTreningowa)
        {
            sesjaTreningowa.UzytkownikId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ModelState.Remove("UzytkownikId");

            if (ModelState.IsValid)
            {
                _context.Add(sesjaTreningowa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sesjaTreningowa);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sesjaTreningowa = await _context.SesjeTreningowe.FindAsync(id);
            if (sesjaTreningowa == null)
            {
                return NotFound();
            }
            ViewData["UzytkownikId"] = new SelectList(_context.Users, "Id", "Id", sesjaTreningowa.UzytkownikId);
            return View(sesjaTreningowa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Data,Opis,UzytkownikId")] SesjaTreningowa sesjaTreningowa)
        {
            if (id != sesjaTreningowa.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sesjaTreningowa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SesjaTreningowaExists(sesjaTreningowa.Id))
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
            ViewData["UzytkownikId"] = new SelectList(_context.Users, "Id", "Id", sesjaTreningowa.UzytkownikId);
            return View(sesjaTreningowa);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sesjaTreningowa = await _context.SesjeTreningowe
                .Include(s => s.Uzytkownik)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sesjaTreningowa == null)
            {
                return NotFound();
            }

            return View(sesjaTreningowa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sesjaTreningowa = await _context.SesjeTreningowe.FindAsync(id);
            if (sesjaTreningowa != null)
            {
                _context.SesjeTreningowe.Remove(sesjaTreningowa);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SesjaTreningowaExists(int id)
        {
            return _context.SesjeTreningowe.Any(e => e.Id == id);
        }
    }
}
