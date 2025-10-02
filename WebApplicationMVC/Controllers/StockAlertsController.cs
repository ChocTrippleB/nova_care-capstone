using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    [Authorize]
    public class StockAlertsController : Controller
    {
        private readonly AppDbContext _context;

        public StockAlertsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var alerts = await _context.StockAlerts
                .Include(a => a.WardMedication).ThenInclude(m => m.Medication)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Consumable)
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            ViewBag.LowStockCount = alerts.Count(a => a.CurrentQuantity < a.ReorderLevel && a.CurrentQuantity > 0);
            ViewBag.OutOfStockCount = alerts.Count(a => a.CurrentQuantity <= 0);
            ViewBag.ExpiringSoonCount = 0; // Placeholder
            ViewBag.PendingOrdersCount = 0; // Placeholder

            return View(alerts);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var alert = await _context.StockAlerts
                .Include(a => a.WardMedication).ThenInclude(m => m.Medication)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Consumable)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alert == null) return NotFound();

            return View(alert);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolve(int id)
        {
            var alert = await _context.StockAlerts
                .Include(a => a.WardMedication)
                .Include(a => a.WardConsumable)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alert == null)
            {
                TempData["Message"] = "Alert not found.";
                return RedirectToAction(nameof(Index));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid requesterId))
            {
                TempData["Message"] = "User not authenticated.";
                return RedirectToAction(nameof(Index));
            }

            int quantityNeeded = alert.ReorderLevel - alert.CurrentQuantity;
            if (quantityNeeded <= 0)
            {
                TempData["Message"] = "No stock needed for this alert.";
                return RedirectToAction(nameof(Index));
            }

            bool alreadyRequested = await _context.StockRequest
                .AnyAsync(r => r.Status == StockRequestStatus.Pending &&
                    r.Items.Any(i => i.WardConsumableId == alert.WardConsumableId || i.WardMedicationId == alert.WardMedicationId));

            if (alreadyRequested)
            {
                TempData["Message"] = "A pending request already exists for this alert.";
                return RedirectToAction(nameof(Index));
            }

            var request = new StockRequest
            {
                RequestedById = requesterId,
                RequestedDate = DateTime.Now,
                Status = StockRequestStatus.Pending,
                Items = new List<StockRequestItem>()
            };

            if (alert.WardConsumableId.HasValue)
            {
                request.Items.Add(new StockRequestItem
                {
                    WardConsumableId = alert.WardConsumableId,
                    RequestedQuantity = quantityNeeded,
                    Reason = "Auto-generated from Stock Alert"
                });
            }
            else if (alert.WardMedicationId.HasValue)
            {
                request.Items.Add(new StockRequestItem
                {
                    WardMedicationId = alert.WardMedicationId,
                    RequestedQuantity = quantityNeeded,
                    Reason = "Auto-generated from Stock Alert"
                });
            }

            _context.StockRequest.Add(request);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Stock request created. Alert will be resolved once request is processed.";
            return RedirectToAction(nameof(Index));
        }
    }
}