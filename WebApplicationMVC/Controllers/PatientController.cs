//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using WebApplicationMVC.Data;
//using WebApplicationMVC.Models;

//namespace WebApplicationMVC.Controllers
//{
//    public class PatientController : Controller
//    {
//        private readonly AppDbContext _context;

//        public PatientController(AppDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Patient
//        public async Task<IActionResult> Index()
//        {
//            var patients = await _context.Patients
//                .Where(p => p.IsActive)
//                //.Include(p => p.Doctor)
//                .Include(p => p.Ward)
//                .Include(p => p.Addresses)
//                .ToListAsync();

//            return View(patients);
//        }

//        // GET: Patient/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var patient = await _context.Patients
//                //.Include(p => p.Doctor)
//                .Include(p => p.Ward)
//                .Include(p => p.Addresses)
//                .FirstOrDefaultAsync(p => p.Id == id);

//            if (patient == null) return NotFound();

//            return View(patient);
//        }

//        // GET: Patient/Create
//        public IActionResult Create()
//        {
//            ViewBag.Doctors = new SelectList(_context.Users, "Id", "FirstName");
//            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name");
//            ViewBag.Beds = _context.Beds.Where(b => !b.IsOccupied).Include(b => b.Ward).ToList();
//            return View();
//        }

//        // POST: Patient/Create  
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            Patient patient,
//            Address address,   
//            int BedId,
//            MedicalHistory medicalHistory)
//        {
//            //debugging 
//            //foreach (var key in ModelState.Keys)
//            //{
//            //    var entry = ModelState[key];
//            //    if (entry.Errors.Count > 0)
//            //    {
//            //        foreach (var error in entry.Errors)
//            //        {
//            //            Console.WriteLine($"{key}: {error.ErrorMessage}");
//            //        }
//            //    }
//            //}
//            if (ModelState.IsValid)
//            {
//                patient.IsActive = true;
//                patient.Admissions. = DateTime.Now;
//                patient.Addresses = new List<Address> { address };
//                patient.MedicalHistory = medicalHistory;

//                _context.Patients.Add(patient);
//                await _context.SaveChangesAsync();

//                var bed = await _context.Beds.FindAsync(BedId);
//                if (bed != null)
//                {
//                    bed.IsOccupied = true;
//                    bed.PatientId = patient.PatientId;
//                    _context.Update(bed);
//                    await _context.SaveChangesAsync();
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            // this on1Repopulates dropdowns if validations fails
//            ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
//            ViewBag.Wards = new SelectList(_context.Wards, "WardId", "Name", patient.WardId);
//            ViewBag.Beds = _context.Beds.Where(b => !b.IsOccupied).ToList();
//            return View(patient);
//        }

//        // GET: Patient/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var patient = await _context.Patients
//                .Include(p => p.Addresses)
//                .FirstOrDefaultAsync(p => p.PatientId == id);
//            if (patient == null) return NotFound();

//            ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
//            ViewBag.Wards = new SelectList(_context.Wards, "WardId", "Name", patient.WardId);
//            return View(patient);
//        }

//        // POST: Patient/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Patient patient)
//        {
//            if (id != patient.PatientId) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(patient);
//                    await _context.SaveChangesAsync();
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Patients.Any(e => e.PatientId == id))
//                        return NotFound();
//                    else
//                        throw;
//                }
//            }

//            ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FirstName", patient.DoctorId);
//            ViewBag.Wards = new SelectList(_context.Wards, "WardId", "Name", patient.WardId);
//            return View(patient);
//        }

//        // GET: Patient/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var patient = await _context.Patients
//                .Include(p => p.Doctor)
//                .Include(p => p.Ward)
//                .FirstOrDefaultAsync(p => p.PatientId == id);

//            if (patient == null) return NotFound();

//            return View(patient);
//        }

//        // POST: Patient/Delete/5 (Hard Delete)
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var patient = await _context.Patients.FindAsync(id);
//            if (patient != null)
//            {
//                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.PatientId);
//                if (bed != null)
//                {
//                    bed.IsOccupied = false;
//                    bed.PatientId = null;
//                    _context.Update(bed);
//                }

//                _context.Patients.Remove(patient);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: Patient/SoftDelete
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> SoftDelete(int id)
//        {
//            var patient = await _context.Patients
//                .Include(p => p.Ward)
//                .FirstOrDefaultAsync(p => p.Id == id);

//            if (patient != null)
//            {
//                patient.IsActive = false;
//                patient.DischargeDate = DateTime.Now;
//                _context.Update(patient);

//                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
//                if (bed != null)
//                {
//                    bed.IsOccupied = false;
//                    bed.PatientId = null;
//                    _context.Update(bed);
//                }

//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: Reactivate
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Reactivate(int id)
//        {
//            var patient = await _context.Patients.FindAsync(id);
//            if (patient != null)
//            {
//                patient.IsActive = true;
//                patient.DischargeDate = null;
//                _context.Update(patient);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        // GET: Search
//        public async Task<IActionResult> Search(string query)
//        {
//            if (string.IsNullOrWhiteSpace(query))
//                return RedirectToAction(nameof(Index));

//            var results = await _context.Patients
//                .Where(p => p.IsActive &&
//                            (p.FirstName + " " + p.LastName).Contains(query))
//                .Include(p => p.)
//                .Include(p => p.Ward)
//                .ToListAsync();

//            return View("Index", results);
//        }

//        // GET: RecycleBin
//        public async Task<IActionResult> RecycleBin()
//        {
//            var dischargedPatients = await _context.Patients
//                .Where(p => !p.IsActive)
//                .Include(p => p.Ward)
//                .ToListAsync();

//            return View(dischargedPatients);
//        }


//Associated with the Discharge and Discharge Instructions process>> REMBU Subsytem


// GET: Patient/DischargeQueue

//public async Task<IActionResult> DischargeQueue()
//{
//	var patients = await _context.Patients
//		.Where(p => p.Status == "ReadyForDischarge")
//		.Include(p => p.DischargeInstructions.Where(di => di.IsDeleted))
//		.ToListAsync();

//	return View(patients);
//}

// GET: Patient/ReviewDischarge/5
//public async Task<IActionResult> ReviewDischarge(int id)
//{
//	var patient = await _context.Patients
//		.Include(p => p.DischargeInstructions.Where(di => di.IsDeleted))
//		.FirstOrDefaultAsync(p => p.Id == id);

//	if (patient == null)
//		return NotFound();

//	return View(patient);
//}

// POST: Patient/FinalizeDischarge/5
//[HttpPost]
//[ValidateAntiForgeryToken]
//public async Task<IActionResult> FinalizeDischarge(int id)
//{
//	var patient = await _context.Patients.FindAsync(id);
//	if (patient == null)
//		return NotFound();
// Include the UserId of the person who's logged in ==RoleId


//	patient.Status = "Discharged";

//	var instructions = await _context.DischargeInstructions
//		.Where(di => di.PatientId == id && di.IsDeleted)
//		.ToListAsync();

//	foreach (var di in instructions)
//	{
//		di.IsReviewedByAdmin = true;
//		di.IsFinalized = true;
//	}

//	await _context.SaveChangesAsync();

//	TempData["SuccessMessage"] = "Patient successfully discharged.";
//	return RedirectToAction(nameof(DischargeQueue));
//}
//    }
//}
