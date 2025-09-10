using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class ConsumableController : Controller
    {
        private readonly AppDbContext _context;
        public ConsumableController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var consumables = await _context.Consumable
                .ToListAsync();

            return View(consumables);
        }

        public IActionResult Create()
        {
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Consumable consumable)
        {
            if(ModelState.IsValid)
                try
                {
                    _context.Consumable.Add(consumable);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "");
                }
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var consumable = await _context.Consumable.FindAsync(id);
            if (consumable == null)
            {
                return NotFound();
            }
            return View(consumable);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Consumable consumable)
        {
            if (id != consumable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Consumable.Update(consumable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConsumableExists(consumable.Id))
                    {
                        return NotFound();
                    }
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(consumable);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var consumable = await _context.Consumable.FirstOrDefaultAsync(m => m.Id == id);
            if (consumable == null)
            {
                return NotFound();
            }

            return View(consumable);
        }

        // POST: Consumables/Delete/5
        [HttpPost, ActionName("Deletet")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consumable = await _context.Consumable.FindAsync(id);
            if (consumable != null)
            {
                var item = await _context.Consumable.FindAsync(id);
                if (item != null)
                {
                    _context.Consumable.Remove(item);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ConsumableExists(int id)
        {
            return _context.Consumable.Any(e => e.Id == id);
        }
    }
}
