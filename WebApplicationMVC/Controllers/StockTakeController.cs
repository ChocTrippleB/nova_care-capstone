                                                                                                                                                                                                                                                        using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.ViewModels.WardStockTake;
using System.Linq;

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
            // Get wards
            var wards = _context.Ward.ToList();

            // Get ward consumables with consumable info
            var wardConsumables = _context.WardConsumable
                .Include(wc => wc.Consumable)
                .ToList();

            ViewBag.Wards = wards;

            // Flatten for JS: simple list for data- attributes
            ViewBag.WardConsumables = wardConsumables.Select(wc => new
            {
                wc.Id,
                wc.WardId,
                Name = wc.Consumable.Name,
                wc.Quantity,
                wc.ReorderLevel
            }).ToList();

            return View(new WardStockTakeViewModel());
        }

        // POST: StockTake/SubmitStockTake
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitStockTake(WardStockTakeViewModel vm)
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
