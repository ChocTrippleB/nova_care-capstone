using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class ScriptManagementController : Controller
    {
        private readonly AppDbContext _context;

        public ScriptManagementController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            return View();
        }


        [HttpPost("create-by-patient")]
        public async Task<IActionResult> CreatePrescriptionByPatient(int patientId)
        {
            // Step 1: Get patient with ward and resources
            var patient = await _context.Patients
                .Include(p => p.Ward)
                    .ThenInclude(w => w.Medications)
                .Include(p => p.Ward)
                    .ThenInclude(w => w.Consumables)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
                return NotFound("Patient not found.");

            if (patient.Ward == null)
                return BadRequest("Patient is not assigned to a ward.");

            // Step 2: Create empty prescription (or pre-fill if needed)
            var prescription = new Prescription
            {
                PatientId = patient.Id,
                DoctorId = GetCurrentDoctorId(), // however you track logged-in doctor
                IssuedDate = DateTime.Now,
                Status = PrescriptionStatus.Pending,
                Notes = $"Auto-created for patient {patient.Id}"
            };

            _context.Prescription.Add(prescription);
            await _context.SaveChangesAsync();

            // Step 3: Return prescription + ward resources
            var result = new
            {
                PrescriptionId = prescription.Id,
                PatientId = patient.Id,
                WardId = patient.Ward.WardId,
                WardName = patient.Ward.Name,
                AvailableMedications = patient.Ward.Medications,
                AvailableConsumables = patient.Ward.Consumables
            };

            return Ok(result);
        }


        // Helper method to get the current logged-in doctor's ID
        private Guid GetCurrentDoctorId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userId, out var doctorId))
            {
                return doctorId;
            }
            throw new InvalidOperationException("Unable to determine current doctor ID.");
        }
    }
}
