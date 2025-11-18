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
    public class PatientMovementController : Controller
    {
        private readonly AppDbContext _context;

        public PatientMovementController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------- LIST --------------------
        public async Task<IActionResult> Index(string searchString)
        {
            var movements = _context.PatientMovement
                                    .Include(p => p.Patient)
                                    .Include(p => p.ToWard)
                                    .Include(p => p.ToBed)
                                    .Include(p => p.MovedBy)
                                    .OrderByDescending(p => p.MovedAt)
                                    .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                movements = movements.Where(m =>
                    m.Patient.FirstName.ToLower().Contains(searchString) ||
                    m.Patient.LastName.ToLower().Contains(searchString) ||
                    m.FromLocation.ToLower().Contains(searchString) ||
                    m.ToLocation.ToLower().Contains(searchString));
            }

            return View(await movements.ToListAsync());
        }

        // -------------------- DETAILS -----------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
                .Include(p => p.ToWard)
                .Include(p => p.ToBed)
                .Include(p => p.FromWard)
                .Include(p => p.MovedBy)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);

            return movement == null ? NotFound() : View(movement);
        }

        // -------------------- CREATE (GET) ------------
        public IActionResult Create(int? patientId)
        {
            var patients = _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToList();
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", patientId);

            var wardLocations = _context.Ward.Select(w => w.Name).ToList();
            var tempLocations = new List<string>
            {
                "X-Ray",
                "Physiotherapy",
                "Radiology",
                "Operating Theatre",
                "Discharged",
                "Emergency"
            };

            ViewBag.Locations = new SelectList(wardLocations.Concat(tempLocations).Distinct());

            ViewBag.Wards = _context.Ward
                .Select(w => new { w.WardId, w.Name })
                .ToList();

            return View();
        }

        // -------------------- CREATE (POST) -----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PatientId,FromLocation,ToLocation,MovedAt,ToWardId,ToBedId,Notes")] PatientMovement patientMovement)
        {
            ModelState.Remove("Patient");

            // --- 1. VALIDATE FOREIGN KEYS ---
            var patient = await _context.Patients
                                .Include(p => p.Ward)
                                .FirstOrDefaultAsync(p => p.Id == patientMovement.PatientId);

            if (patient == null)
            {
                ModelState.AddModelError("PatientId", "The selected patient could not be found.");
            }
            else
            {
                patientMovement.FromWardId = patient.WardId;
            }

            // --- 2. CHECK IF DESTINATION IS A WARD ---
            var destinationWard = await _context.Ward
                .FirstOrDefaultAsync(w => w.Name == patientMovement.ToLocation);

            if (destinationWard != null)
            {
                // Destination is a ward - ensure ToWardId is set and bed is selected
                patientMovement.ToWardId = destinationWard.WardId;

                if (!patientMovement.ToBedId.HasValue)
                {
                    ModelState.AddModelError("ToBedId", "Please select a bed when moving to a ward.");
                }
            }
            else
            {
                // Destination is NOT a ward (temporary location) - clear ward/bed values
                patientMovement.ToWardId = null;
                patientMovement.ToBedId = null;
            }

            // --- 3. ADDITIONAL VALIDATIONS ---
            if (patientMovement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }
            if (patientMovement.FromLocation == patientMovement.ToLocation)
            {
                ModelState.AddModelError("ToLocation", "From Location and To Location cannot be the same.");
            }

            // Check for bed occupation
            if (patientMovement.ToBedId.HasValue)
            {
                var bed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                if (bed != null && bed.IsOccupied && bed.PatientId != patientMovement.PatientId)
                {
                    ModelState.AddModelError("ToBedId", "Selected bed is already occupied by another patient.");
                }
            }

            // --- 4. SAVE CHANGES ---
            if (ModelState.IsValid)
            {
                // Handle bed allocation for ward transfers
                if (patientMovement.ToWardId.HasValue && patientMovement.ToBedId.HasValue)
                {
                    // Release patient's current bed (if any)
                    var currentBed = await _context.Beds
                        .FirstOrDefaultAsync(b => b.PatientId == patientMovement.PatientId);

                    if (currentBed != null)
                    {
                        currentBed.IsOccupied = false;
                        currentBed.PatientId = null;
                        _context.Update(currentBed);
                    }

                    // Assign new bed to patient
                    var newBed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                    if (newBed != null)
                    {
                        newBed.IsOccupied = true;
                        newBed.PatientId = patientMovement.PatientId;
                        _context.Update(newBed);
                    }

                    // Update patient's ward
                    patient.WardId = patientMovement.ToWardId.Value;
                    _context.Update(patient);

                    patientMovement.Type = MovementType.Transfer;
                }
                else
                {
                    // Temporary movement - release bed but don't assign new one
                    var currentBed = await _context.Beds
                        .FirstOrDefaultAsync(b => b.PatientId == patientMovement.PatientId);

                    if (currentBed != null)
                    {
                        currentBed.IsOccupied = false;
                        currentBed.PatientId = null;
                        _context.Update(currentBed);
                    }

                    // Don't clear patient's ward for temporary movements
                    // They will return to their ward after the temporary movement
                    patientMovement.Type = MovementType.Temporary;
                }

                _context.PatientMovement.Add(patientMovement);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Patient movement successfully logged.";
                return RedirectToAction(nameof(Index));
            }

            // If we got here, something failed - reload dropdowns
            LoadDropDowns(patientMovement.PatientId, patientMovement.ToWardId, patientMovement.ToBedId);
            return View(patientMovement);
        }

        // -------------------- EDIT (GET) -------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement.FindAsync(id);
            if (movement == null) return NotFound();

            LoadDropDowns(movement.PatientId, movement.ToWardId, movement.ToBedId);
            return View(movement);
        }

        // -------------------- EDIT (POST) -------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt,ToWardId,ToBedId,Notes")]
            PatientMovement movement)
        {
            if (id != movement.PatientMovementId) return NotFound();
            ModelState.Remove("Patient");

            // Check if destination is a ward
            var destinationWard = await _context.Ward
                .FirstOrDefaultAsync(w => w.Name == movement.ToLocation);

            if (destinationWard != null)
            {
                movement.ToWardId = destinationWard.WardId;

                if (!movement.ToBedId.HasValue)
                {
                    ModelState.AddModelError("ToBedId", "Please select a bed when moving to a ward.");
                }
            }
            else
            {
                movement.ToWardId = null;
                movement.ToBedId = null;
            }

            if (movement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }

            // Check for bed occupation (excluding current patient)
            if (movement.ToBedId.HasValue)
            {
                var bed = await _context.Beds.FindAsync(movement.ToBedId.Value);
                if (bed != null && bed.IsOccupied && bed.PatientId != movement.PatientId)
                {
                    ModelState.AddModelError("ToBedId", "Selected bed is already occupied by another patient.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (movement.ToWardId.HasValue && movement.ToBedId.HasValue)
                    {
                        // Release current bed
                        var currentBed = await _context.Beds
                            .FirstOrDefaultAsync(b => b.PatientId == movement.PatientId);

                        if (currentBed != null)
                        {
                            currentBed.IsOccupied = false;
                            currentBed.PatientId = null;
                            _context.Update(currentBed);
                        }

                        // Assign new bed
                        var newBed = await _context.Beds.FindAsync(movement.ToBedId);
                        if (newBed != null)
                        {
                            newBed.IsOccupied = true;
                            newBed.PatientId = movement.PatientId;
                            _context.Update(newBed);
                        }

                        // Update patient ward
                        var patient = await _context.Patients.FindAsync(movement.PatientId);
                        if (patient != null)
                        {
                            patient.WardId = movement.ToWardId.Value;
                            _context.Update(patient);
                        }

                        movement.Type = MovementType.Transfer;
                    }
                    else
                    {
                        // Temporary movement
                        var currentBed = await _context.Beds
                            .FirstOrDefaultAsync(b => b.PatientId == movement.PatientId);

                        if (currentBed != null)
                        {
                            currentBed.IsOccupied = false;
                            currentBed.PatientId = null;
                            _context.Update(currentBed);
                        }

                        // Don't clear patient's ward for temporary movements
                        movement.Type = MovementType.Temporary;
                    }

                    _context.Update(movement);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Patient movement updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientMovementExists(movement.PatientMovementId))
                        return NotFound();
                    else
                        throw;
                }
            }

            LoadDropDowns(movement.PatientId, movement.ToWardId, movement.ToBedId);
            return View(movement);
        }

        // -------------------- DELETE (GET) ------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
                .Include(p => p.ToWard)
                .Include(p => p.ToBed)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);

            return movement == null ? NotFound() : View(movement);
        }

        // -------------------- DELETE (POST) ------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movement = await _context.PatientMovement.FindAsync(id);
            if (movement != null)
            {
                _context.PatientMovement.Remove(movement);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Patient movement deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        // -------------------- AJAX Endpoints -----------------
        [HttpGet]
        public IActionResult GetBedsByWard(int wardId)
        {
            var beds = _context.Beds
                .Where(b => b.WardId == wardId && !b.IsOccupied)
                .Select(b => new { bedId = b.BedId, name = b.Name })
                .ToList();

            return Json(beds);
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientLocation(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            string location = patient.Ward?.Name ?? "Emergency";
            return Json(new { fromLocation = location });
        }

        // -------------------- Helpers -----------------
        private bool PatientMovementExists(int id)
        {
            return _context.PatientMovement.Any(e => e.PatientMovementId == id);
        }

        private void LoadDropDowns(int? selectedPatient, int? selectedWard, int? selectedBed)
        {
            var patients = _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToList();
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", selectedPatient);

            var wardLocations = _context.Ward.Select(w => w.Name).ToList();
            var tempLocations = new List<string>
            {
                "X-Ray",
                "Physiotherapy",
                "Radiology",
                "Operating Theatre",
                "Discharged",
                "Emergency"
            };
            ViewBag.Locations = new SelectList(wardLocations.Concat(tempLocations).Distinct());

            ViewBag.Wards = _context.Ward
                .Select(w => new { w.WardId, w.Name })
                .ToList();

            var beds = selectedWard.HasValue
                ? _context.Beds
                    .Where(b => b.WardId == selectedWard && !b.IsOccupied)
                    .Select(b => new { b.BedId, b.Name })
                    .ToList<object>()
                : new List<object>();

            ViewBag.Beds = new SelectList(beds, "BedId", "Name", selectedBed);
        }
    }
}