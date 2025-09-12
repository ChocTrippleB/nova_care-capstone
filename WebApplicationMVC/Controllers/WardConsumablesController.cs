using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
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
                    WardName = wc.Ward.Name,
                    Quantity = wc.Quantity,
                    ReorderLevel = wc.ReorderLevel,
                    LastUpdated = wc.LastUpdated
                })
                .ToListAsync();

            return View(items);
        }

        // GET: WardConsumables/Create
        public IActionResult Create()
        {
            var vm = new WardConsumableViewModel
            {
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWards = _context.Ward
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
                vm.AvailableWards = _context.Ward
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
    }
}
