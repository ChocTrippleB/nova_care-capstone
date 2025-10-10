using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
    [Authorize]
    public class ScriptManagementController : Controller
    {
        private readonly AppDbContext _context;

        public ScriptManagementController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================
        // DASHBOARD / INDEX
        // ============================================
        public async Task<IActionResult> Index()
        {
            var prescriptions = _context.Prescription
                .Include(p => p.Patient)
                    .ThenInclude(p => p.Ward)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardMedication)
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardConsumable)
                .AsQueryable();

            // Role-based filtering
            if (User.IsInRole("Doctor"))
            {
                var doctorId = GetCurrentDoctorId();
                prescriptions = prescriptions.Where(p => p.DoctorId == doctorId);
            }
            else if (User.IsInRole("Nurse") || User.IsInRole("Matron"))
            {
                prescriptions = prescriptions.Where(p => p.Status == PrescriptionStatus.Processed);
            }

            var list = await prescriptions
                .OrderByDescending(p => p.IssuedDate)
                .ToListAsync();

            return View(list);
        }

        // ============================================
        // CREATE (GET) - FOR DOCTORS
        // ============================================
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create(int patientId)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                    .ThenInclude(w => w.Medications)
                        .ThenInclude(m => m.Medication)
                .Include(p => p.Ward)
                    .ThenInclude(w => w.Consumables)
                        .ThenInclude(c => c.Consumable)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
                return NotFound("Patient not found.");
            if (patient.Ward == null)
                return BadRequest("Patient is not assigned to a ward.");

            var viewModel = new PrescriptionCreateViewModel
            {
                Patient = patient,
                PatientId = patient.Id,
                WardMedications = patient.Ward.Medications.ToList(),
                WardConsumables = patient.Ward.Consumables.ToList()
            };

            return View(viewModel);
        }

        // ============================================
        // CREATE (POST)
        // ============================================
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrescriptionCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var doctorId = GetCurrentDoctorId();

            var prescription = new Prescription
            {
                PatientId = model.PatientId,
                DoctorId = doctorId,
                Notes = model.Notes,
                Status = PrescriptionStatus.Pending,
                IssuedDate = DateTime.Now
            };

            foreach (var item in model.Items)
            {
                var newItem = new PrescriptionItem
                {
                    Frequency = item.Frequency,
                    Duration = item.Duration
                };

                if (item.Type == "Medication")
                    newItem.WardMedicationId = item.ItemId;
                else if (item.Type == "Consumable")
                    newItem.WardConsumableId = item.ItemId;

                prescription.Items.Add(newItem);
            }

            _context.Prescription.Add(prescription);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Prescription created and pending approval.";
            return RedirectToAction(nameof(Index));
        }

        // ============================================
        // DETAILS
        // ============================================
        public async Task<IActionResult> Details(int id)
        {
            var prescription = await _context.Prescription
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardMedication)
                        .ThenInclude(wm => wm.Medication)
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardConsumable)
                        .ThenInclude(wc => wc.Consumable)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
                return NotFound();

            // Access control: nurses/matrons only see approved ones
            if ((User.IsInRole("Nurse") || User.IsInRole("Matron")) &&
                prescription.Status != PrescriptionStatus.Processed)
                return Forbid();

            return View(prescription);
        }

        // ============================================
        // APPROVE / REJECT (ADMIN + MANAGER)
        // ============================================
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            var prescription = await _context.Prescription
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardMedication)
                .Include(p => p.Items)
                    .ThenInclude(i => i.WardConsumable)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
                return NotFound();

            if (prescription.Status != PrescriptionStatus.Pending)
            {
                TempData["Error"] = "Only pending prescriptions can be approved.";
                return RedirectToAction(nameof(Index));
            }

            prescription.Status = PrescriptionStatus.Processed;
            prescription.UpdatedDate = DateTime.Now;

            // Deduct ward stock
            foreach (var item in prescription.Items)
            {
                if (item.WardMedication != null)
                    item.WardMedication.Quantity = Math.Max(0, item.WardMedication.Quantity - 1);

                if (item.WardConsumable != null)
                    item.WardConsumable.Quantity = Math.Max(0, item.WardConsumable.Quantity - 1);
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Prescription approved and stock updated.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var prescription = await _context.Prescription.FindAsync(id);
            if (prescription == null)
                return NotFound();

            prescription.Status = PrescriptionStatus.Cancelled;
            prescription.CancellationReason = reason;
            prescription.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Message"] = "Prescription rejected.";
            return RedirectToAction(nameof(Index));
        }

        // ============================================
        // HELPER - CURRENT DOCTOR
        // ============================================
        private Guid GetCurrentDoctorId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userId, out var doctorId))
                return doctorId;

            throw new InvalidOperationException("Unable to determine logged-in doctor ID.");
        }
    }
}
