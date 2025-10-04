using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class SupplierOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SupplierOrders
        public async Task<IActionResult> Index()
        {
            return View(await _context.SupplierOrders
                .Include(o => o.Items)
                .ToListAsync());
        }

        // GET: SupplierOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: SupplierOrders/Create
        public IActionResult Create()
        {
            // Prepare a SupplierOrder with one empty item so the view can bind to Items[0].*
            var order = new SupplierOrder
            {
                Items = new List<SupplierOrderItem> { new SupplierOrderItem() }
            };
            return View(order);
        }

        // POST: SupplierOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierOrder order)
        {
            if (ModelState.IsValid)
            {
                order.OrderAt = DateTime.UtcNow;
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: SupplierOrders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders.FindAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // POST: SupplierOrders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplierOrder order)
        {
            if (id != order.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.SupplierOrders.Any(e => e.Id == order.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: SupplierOrders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: SupplierOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.SupplierOrders.FindAsync(id);
            if (order != null)
            {
                _context.SupplierOrders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
