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
        public async Task<IActionResult> Index()
        {
            var movements = _context.PatientMovement
                                    .Include(p => p.Patient);
            return View(await movements.ToListAsync());
        }

        // -------------------- DETAILS -----------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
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
            // Use the actual anonymous type member name "Id"
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", patientId);

            ViewBag.Locations = new SelectList(new[]
            {
                "General Ward","ICU","Emergency","Pediatrics","Radiology","Operating Theatre"
            });

            // Controller must provide Wards (plural) because view iterates ViewBag.Wards
            ViewBag.Wards = _context.Ward
                .Select(w => new { w.WardId, w.Name })
                .ToList();

            return View();
        }

        // -------------------- CREATE (POST) -----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt,ToLocationId,ToBedId")] PatientMovement patientMovement,
            int? BedId)
        {
            // Remove navigation property from validation
            ModelState.Remove("Patient");

            // Custom validation: If moving to a ward, bed selection is required
            if (patientMovement.ToWardId.HasValue && !patientMovement.ToBedId.HasValue)
            {
                ModelState.AddModelError("ToBedId", "Please select a bed when moving to a ward.");
            }

            // Validate FromLocation and ToLocation are different
            //if (!string.IsNullOrEmpty(patientMovement.FromLocation) &&
            //    !string.IsNullOrEmpty(patientMovement.ToLocation) &&
            //    patientMovement.FromLocation.Equals(patientMovement.ToLocation, StringComparison.OrdinalIgnoreCase))
            //{
            //    ModelState.AddModelError("ToLocation", "Destination must be different from the starting location.");
            //}

            // Validate movement date is not in the future
            if (patientMovement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }

            // Check if bed is already occupied (if specified)
            if (patientMovement.ToBedId.HasValue)
            {
                var bed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                if (bed != null && bed.IsOccupied && bed.PatientId != patientMovement.PatientId)
                {
                    ModelState.AddModelError("ToBedId", "Selected bed is already occupied.");
                }
            }

            if (ModelState.IsValid)
            {
                // Handle bed reassignment if moving to a new ward/bed
                if (patientMovement.ToWardId.HasValue && patientMovement.ToBedId.HasValue)
                {
                    // Free up current bed
                    var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patientMovement.PatientId);
                    if (currentBed != null)
                    {
                        currentBed.IsOccupied = false;
                        currentBed.PatientId = null;
                        _context.Update(currentBed);
                    }

                    // Assign new bed
                    var newBed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                    if (newBed != null)
                    {
                        newBed.IsOccupied = true;
                        newBed.PatientId = patientMovement.PatientId;
                        _context.Update(newBed);

                        // Update patient's ward
                        var patient = await _context.Patients.FindAsync(patientMovement.PatientId);
                        if (patient != null)
                        {
                            patient.WardId = patientMovement.ToWardId.Value;
                            _context.Update(patient);
                        }
                    }
                }

                _context.PatientMovement.Add(patientMovement);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Repopulate dropdowns if validation fails
            LoadDropDowns(patientMovement.PatientId, patientMovement.ToWardId, patientMovement.ToBedId);
            return View(patientMovement);
        }

        // -------------------- EDIT (GET) --------------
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
            [Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt,ToLocationId,ToBedId")]
            PatientMovement movement)
        {
            if (id != movement.PatientMovementId) return NotFound();

            // Remove navigation property from validation
            ModelState.Remove("Patient");

            // Custom validations
            if (movement.ToWardId.HasValue && !movement.ToBedId.HasValue)
            {
                ModelState.AddModelError("ToBedId", "Please select a bed for the chosen ward.");
            }

            //if (!string.IsNullOrEmpty(movement.FromLocation) &&
            //    !string.IsNullOrEmpty(movement.ToLocation) &&
            //    movement.FromLocation.Equals(movement.ToLocation, StringComparison.OrdinalIgnoreCase))
            //{
            //    ModelState.AddModelError("ToLocation", "Destination must be different from the starting location.");
            //}

            if (movement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Bed reassignment only if ward/bed specified
                    if (movement.ToWardId.HasValue && movement.ToBedId.HasValue)
                    {
                        var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == movement.PatientId);
                        if (currentBed != null)
                        {
                            currentBed.IsOccupied = false;
                            currentBed.PatientId = null;
                        }

                        var newBed = await _context.Beds.FindAsync(movement.ToBedId);
                        if (newBed != null)
                        {
                            newBed.IsOccupied = true;
                            newBed.PatientId = movement.PatientId;
                        }

                        // Update patient's ward
                        var patient = await _context.Patients.FindAsync(movement.PatientId);
                        if (patient != null)
                        {
                            patient.WardId = movement.ToWardId.Value;
                            _context.Update(patient);
                        }
                    }

                    _context.Update(movement);
                    await _context.SaveChangesAsync();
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

        // -------------------- DELETE ------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);

            return movement == null ? NotFound() : View(movement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movement = await _context.PatientMovement.FindAsync(id);
            if (movement != null)
            {
                _context.PatientMovement.Remove(movement);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetBedsByWard(int wardId)
        {
            var beds = _context.Beds
                .Where(b => b.WardId == wardId && !b.IsOccupied)
                .Select(b => new { b.BedId, b.Name })
                .ToList();

            return Json(beds);
        }

        // -------------------- Helpers -----------------
        private bool PatientMovementExists(int id)
        {
            return _context.PatientMovement.Any(e => e.PatientMovementId == id);
        }

        /// <summary>
        /// Centralized dropdown loader to avoid repetition
        /// </summary>
        private void LoadDropDowns(int? selectedPatient, int? selectedWard, int? selectedBed)
        {
            var patients = _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToList();
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", selectedPatient);

            var locations = new List<string>
            {
                "General Ward","ICU","Emergency","Pediatrics","Radiology","Operating Theatre"
            };
            ViewBag.Locations = new SelectList(locations);

            // Provide Wards (the view expects ViewBag.Wards)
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