using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels.StockAlert;
using WebApplicationMVC.ViewModels.WardConsumables;

namespace WebApplicationMVC.Controllers
{
    public class WardConsumablesController : Controller
    {
        private readonly AppDbContext _context;

        public WardConsumablesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: WardConsumables
        public async Task<IActionResult> Index()
        {
            var items = await _context.WardConsumable
                .Include(wc => wc.Consumable)
                .Include(wc => wc.Ward)
                .Select(wc => new WardConsumableViewModel
                {
                    Id = wc.Id,
                    ConsumableId = wc.ConsumableId,
                    ConsumableName = wc.Consumable.Name,
                    WardId = wc.WardId,
                    WardName = wc.Ward.Name ?? string.Empty,
                    Quantity = wc.Quantity,
                    ReorderLevel = wc.ReorderLevel,
                    LastUpdated = wc.LastUpdated
                })
                .ToListAsync();

            //I am check if the alert exists before doing one.
            var alertsToAdd = new List<StockAlert>();

            foreach (var item in items.Where(i => i.Quantity < i.ReorderLevel))
            {
                bool alertExists = await _context.StockAlerts
                    .AnyAsync(a => a.WardConsumableId == item.Id && !a.IsResolved);

                if (!alertExists)
                {
                    // Find the InventoryItem for this Consumable
                    var inventoryItem = await _context.Inventory
                        .FirstOrDefaultAsync(ii => ii.ConsumableId == item.ConsumableId);

                    if (inventoryItem != null)
                    {
                        alertsToAdd.Add(new StockAlert
                        {
                            WardConsumableId = item.Id,
                            InventoryItemId = inventoryItem.Id, // Set the FK here
                            CurrentQuantity = item.Quantity,
                            ReorderLevel = item.ReorderLevel
                        });
                    }
                    // Optionally, handle the case where no InventoryItem is found
                }
            }

            if (alertsToAdd.Any())
            {
                _context.StockAlerts.AddRange(alertsToAdd);
                await _context.SaveChangesAsync();
            }


            var vm = new WardConsumableIndexViewModel
            {
                Items = items,
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // GET: WardConsumables/Create
        public IActionResult Create()
        {
            var vm = new WardConsumableViewModel
            {
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardConsumables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WardConsumableViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
                vm.AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList();
                return View(vm);
            }

            var entity = new WardConsumable
            {
               
                ConsumableId = vm.ConsumableId,
                WardId = vm.WardId,
                Quantity = vm.Quantity,
                ReorderLevel = vm.ReorderLevel,
                LastUpdated = DateTime.Now
            };

            _context.WardConsumable.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: WardConsumables/Edit/5
        public async Task<IActionResult> Edit(int wardId, int consumableId)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == wardId && w.ConsumableId == consumableId);

            if (wc == null) return NotFound();

            var vm = new WardConsumableViewModel
            {
                Id = wc.Id,
                ConsumableId = wc.ConsumableId,
                WardId = wc.WardId,
                Quantity = wc.Quantity,
                ReorderLevel = wc.ReorderLevel,
                LastUpdated = wc.LastUpdated,
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardConsumables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WardConsumableViewModel vm)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == vm.WardId && w.ConsumableId == vm.ConsumableId);

            if (wc == null) return NotFound();

            wc.Quantity = vm.Quantity;
            wc.ReorderLevel = vm.ReorderLevel;
            wc.LastUpdated = vm.LastUpdated;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: WardConsumables/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var wc = await _context.WardConsumable
                .Include(w => w.Consumable)
                .Include(w => w.Ward)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (wc == null) return NotFound();

            var vm = new WardConsumableViewModel
            {
                Id = wc.Id,
                ConsumableName = wc.Consumable.Name,
                WardName = wc.Ward.Name ?? string.Empty,
                Quantity = wc.Quantity,
                ReorderLevel = wc.ReorderLevel,
                LastUpdated = wc.LastUpdated
            };

            return View(vm);
        }

        // POST: WardConsumables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int wardId, int consumableId)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == wardId && w.ConsumableId == consumableId);

            if (wc == null) return NotFound();

            _context.WardConsumable.Remove(wc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
