using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class BedsController : Controller
    {
        private readonly AppDbContext _context;

        public BedsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Beds
        // Optional query params: ?wardId=1&onlyAvailable=true
        public async Task<IActionResult> Index(int? wardId, bool onlyAvailable = false)
        {
            var bedsQuery = _context.Beds
                .Include(b => b.Patient)
                .Include(b => b.Ward)
                .AsQueryable();

            if (wardId.HasValue)
                bedsQuery = bedsQuery.Where(b => b.WardId == wardId);

            if (onlyAvailable)
                bedsQuery = bedsQuery.Where(b => !b.IsOccupied);

            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", wardId);
            ViewBag.OnlyAvailable = onlyAvailable;

            return View(await bedsQuery.ToListAsync());
        }

        // GET: Beds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var bed = await _context.Beds
                .Include(b => b.Patient)
                .Include(b => b.Ward)
                .FirstOrDefaultAsync(m => m.BedId == id);

            if (bed == null) return NotFound();

            return View(bed);
        }

        // GET: Beds/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients.Where(p => p.IsActive), "PatientId", "FirstName");
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        // POST: Beds/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BedId,Name,WardId,IsOccupied,PatientId")] Bed bed)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bed);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["PatientId"] = new SelectList(_context.Patients.Where(p => p.IsActive), "PatientId", "FirstName", bed.PatientId);
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name", bed.WardId);
            return View(bed);
        }

        // GET: Beds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var bed = await _context.Beds.FindAsync(id);
            if (bed == null) return NotFound();

            ViewData["PatientId"] = new SelectList(_context.Patients.Where(p => p.IsActive), "PatientId", "FirstName", bed.PatientId);
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name", bed.WardId);
            return View(bed);
        }

        // POST: Beds/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BedId,Name,WardId,IsOccupied,PatientId")] Bed bed)
        {
            if (id != bed.BedId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bed);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BedExists(bed.BedId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["PatientId"] = new SelectList(_context.Patients.Where(p => p.IsActive), "PatientId", "FirstName", bed.PatientId);
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name", bed.WardId);
            return View(bed);
        }

        // GET: Beds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var bed = await _context.Beds
                .Include(b => b.Patient)
                .Include(b => b.Ward)
                .FirstOrDefaultAsync(m => m.BedId == id);

            if (bed == null) return NotFound();

            return View(bed);
        }

        // POST: Beds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bed = await _context.Beds.FindAsync(id);
            if (bed != null)
            {
                _context.Beds.Remove(bed);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BedExists(int id)
        {
            return _context.Beds.Any(e => e.BedId == id);
        }
    }
}
