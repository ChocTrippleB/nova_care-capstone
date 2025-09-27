using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class PatientMovementsController : Controller
    {
        private readonly AppDbContext _context;

        public PatientMovementsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientMovements
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.PatientMovement.Include(p => p.Patient);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: PatientMovements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientMovement = await _context.PatientMovement
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);
            if (patientMovement == null)
            {
                return NotFound();
            }

            return View(patientMovement);
        }

        // GET: PatientMovements/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "FullName");

            // ✅ Locations list for dropdowns
            var locations = new List<string>
        {
            "General Ward",
            "ICU",
            "Emergency",
            "Pediatrics",
            "Radiology",
            "Operating Theatre"
        };
            ViewBag.Locations = new SelectList(locations);

            return View();
        }

        // GET: PatientMovements/Edit/5
        // GET: PatientMovements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patientMovement = await _context.PatientMovement.FindAsync(id);
            if (patientMovement == null) return NotFound();

            // Populate patients
            ViewData["PatientId"] = new SelectList(
                _context.Patients, "PatientId", "FullName", patientMovement.PatientId);

            
            var locations = new List<string>
            {
                        "General Ward",
                        "ICU",
                        "Emergency",
                        "Pediatrics",
                        "Radiology",
                        "Operating Theatre"
            };

            ViewBag.Locations = new SelectList(locations);

            return View(patientMovement);
        }


        // POST: PatientMovements/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt")]
    PatientMovement patientMovement)
        {
            // Safety check – make sure the URL id matches the model id
            if (id != patientMovement.PatientMovementId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Attach and mark as modified so EF updates only the supplied fields
                    _context.Attach(patientMovement);
                    _context.Entry(patientMovement).State = EntityState.Modified;

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientMovementExists(patientMovement.PatientMovementId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw; 
                    }
                }
            }

            // If validation fails, repopulate the drop-down with full patient names
            ViewData["PatientId"] = new SelectList(
                _context.Patients,
                "PatientId",
                "FullName",           
                patientMovement.PatientId
            );

            return View(patientMovement);
        }
        // POST: PatientMovements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt")]
                                        PatientMovement patientMovement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientMovement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // repopulate on validation error
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "FullName", patientMovement.PatientId);
            ViewBag.Locations = new SelectList(new[]
            {
        "General Ward","ICU","Emergency","Pediatrics","Radiology","Operating Theatre"
    });

            return View(patientMovement);
        }


        // GET: PatientMovements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientMovement = await _context.PatientMovement
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);
            if (patientMovement == null)
            {
                return NotFound();
            }

            return View(patientMovement);
        }

        // POST: PatientMovements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientMovement = await _context.PatientMovement.FindAsync(id);
            if (patientMovement != null)
            {
                _context.PatientMovement.Remove(patientMovement);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientMovementExists(int id)
        {
            return _context.PatientMovement.Any(e => e.PatientMovementId == id);
        }
    }
}
