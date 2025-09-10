using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;

        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Patient
        public async Task<IActionResult> Index()
        {
            var patients = await _context.Patients
                .Where(p => p.IsActive)
                //.Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View(patients);
        }

        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                //.Include(p => p.Doctor)
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // GET: Patient/Create
        public IActionResult Create()
        {
            //ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName");
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name");
            ViewBag.Beds = _context.Beds.ToList();//so it can include the beds avail
            return View();
        }

        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient, int BedId)
        {
            if (ModelState.IsValid)
            {
                patient.IsActive = true;
                //patient.AdmissionDate = DateTime.Now;
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                // Assign bed to patient
                var bed = await _context.Beds.FindAsync(BedId);
                if (bed != null)
                {
                    bed.IsOccupied = true;
                    bed.PatientId = patient.Id;
                    _context.Update(bed);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            //ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            ViewBag.Beds = _context.Beds.ToList();
            return View(patient);
        }


        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            //ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            return View(patient);
        }

        // POST: Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Patients.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
            }

            //ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            return View(patient);
        }

        // GET: Patient/Delete/5 (Confirmation page for Hard Delete)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                //.Include(p => p.Doctor)
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // POST: Patient/Delete/5 (Hard Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                // Frees the bed before deleting patient
                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
                if (bed != null)
                {
                    bed.IsOccupied = false;
                    bed.PatientId = null;
                    _context.Update(bed);
                }

                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //soft delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient != null)
            {
                // this Marks patient as inactive
                patient.IsActive = false;
                //patient.DischargeDate = DateTime.Now;
                _context.Update(patient);

                // Find bed and free it
                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
                if (bed != null)
                {
                    bed.IsOccupied = false;
                    bed.PatientId = null;
                    _context.Update(bed);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        //// POST: Patient/Reactivate/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Reactivate(int id)
        //{
        //    var patient = await _context.Patients.FindAsync(id);
        //    if (patient != null)
        //    {
        //        patient.IsActive = true;
        //        _context.Update(patient);
        //        await _context.SaveChangesAsync();
        //    }
        //    return RedirectToAction(nameof(Index));
        //}

        // GET: Patient/Search?query=...
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction(nameof(Index));

            var results = await _context.Patients
                .Where(p => p.IsActive && (p.FirstName + " " + p.LastName).Contains(query))
                //.Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View("Index", results);
        }
        // GET: RecycleBin
        public async Task<IActionResult> RecycleBin()
        {
            var dischargedPatients = await _context.Patients
                .Where(p => !p.IsActive)
                .Include(p => p.Ward)
                .ToListAsync();

            return View(dischargedPatients);
        }

        // POST: Reactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                patient.IsActive = true;
                //patient.DischargeDate = null;
                _context.Update(patient);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
