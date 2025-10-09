                                                                                                                                                                                                                                                        using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels.WardtockTake;

namespace WebApplicationMVC.Controllers
{
    public class StockTakeController : Controller
    {
        private readonly AppDbContext _context;

        public StockTakeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: StockTake
        public IActionResult Index()
        {
            // Get Ward
            var Ward = _context.Ward.ToList();

            // Get ward consumables with consumable info
            var wardConsumables = _context.WardConsumable
                .Include(wc => wc.Consumable)
                .ToList();

            ViewBag.Ward = Ward;

            // Flatten for JS: simple list for data- attributes
            ViewBag.WardConsumables = wardConsumables.Select(wc => new
            {
                wc.Id,
                wc.WardId,
                Name = wc.Consumable.Name,
                wc.Quantity,
                wc.ReorderLevel
            }).ToList();

            return View(new WardtockTakeViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExistingToInventory()
        {
            var consumables = await _context.Consumable
                .Where(c => c.IsActive)
                .ToListAsync();

            var existingIds = await _context.Inventory
                .Where(i => i.ConsumableId != null)
                .Select(i => i.ConsumableId.Value)
                .ToListAsync();

            int addedCount = 0;

            foreach (var c in consumables)
            {
                if (existingIds.Contains(c.Id)) continue;

                _context.Inventory.Add(new InventoryItem
                {
                    ConsumableId = c.Id,
                    Quantity = 0
                });
                addedCount++;
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = $"{addedCount} consumables added to inventory.";
            return RedirectToAction(nameof(Index));
        }


        // POST: StockTake/SubmitStockTake
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitStockTake(WardtockTakeViewModel vm)
        {
            if (vm.Items != null && vm.Items.Any())
            {
                foreach (var item in vm.Items)
                {
                    var wc = _context.WardConsumable.Find(item.WardConsumableId);
                    if (wc != null)
                    {
                        wc.Quantity = item.CountedQuantity;
                        wc.LastUpdated = vm.StockTakeDate;
                    }
                }

                _context.SaveChanges();
            }

            TempData["Success"] = "Stock take submitted successfully!";
            return RedirectToAction("Index");
        }
    }
}
