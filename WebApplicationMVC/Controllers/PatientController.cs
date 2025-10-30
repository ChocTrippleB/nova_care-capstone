using AspNetCoreGeneratedDocument;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public readonly IWebHostEnvironment _env;

        public PatientController(AppDbContext context, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager,IWebHostEnvironment env)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _env = env;
		}

        // GET: Patient
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .Include(p => p.Addresses)
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(p =>
                    (p.FirstName + " " + p.LastName).Contains(searchString) ||
                    (p.Ward != null && p.Ward.Name.Contains(searchString))
                );
            }

            var patients = await query.ToListAsync();

            
            ViewBag.ActivePatientsCount = patients.Count(p => p.IsActive);
            ViewBag.ReadyForDischargeCount = patients.Count(p => p.Status == "ReadyForDischarge");

            return View(patients);
        }



        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .Include(p => p.Addresses)
                .Include(p => p.PatientMovements)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // GET: Patient/Create
        public async Task<IActionResult> Create()
        {
            Patient? patient = null;

            // Check if a patient is being reactivated
            if (TempData["ReactivatePatientId"] is int reactivateId)
            {
                patient = await _context.Patients
                    .Include(p => p.Addresses)
                    .Include(p => p.MedicalHistory)
                    .FirstOrDefaultAsync(p => p.Id == reactivateId);

                if (patient != null)
                {
                    //  for re-admission
                    patient.IsActive = true;
                    patient.Status = "Admitted";
                    patient.DischargeDate = null;
                }
            }

            // Dropdowns
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");

            
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", (Guid?)patient?.DoctorId);

            
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", (int?)patient?.WardId);

           
            ViewBag.Beds = _context.Beds
                .Where(b => !b.IsOccupied)
                .Include(b => b.Ward)
                .ToList();

            return View(patient ?? new Patient());
        }







        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    Patient patient,
    Address address,
    int? BedId,
    MedicalHistory medicalHistory)
        {
            if (patient == null)
                return BadRequest("Patient data is required.");

            // Remove validation for fields we'll set programmatically
            ModelState.Remove("medicalHistory.Id");
            ModelState.Remove("medicalHistory.Patient");
            ModelState.Remove("medicalHistory.CreatedOn");

            if (ModelState.IsValid)
            {
                Patient? existingPatient = null;

                // Check if this is a reactivated patient
                if (TempData["ReactivatePatientId"] is int reactivateId)
                {
                    existingPatient = await _context.Patients
                        .Include(p => p.Addresses)
                        .Include(p => p.MedicalHistory)
                        .FirstOrDefaultAsync(p => p.Id == reactivateId);
                }

                if (existingPatient != null)
                {
                    // Update existing patient
                    existingPatient.FirstName = patient.FirstName;
                    existingPatient.LastName = patient.LastName;
                    existingPatient.DoctorId = patient.DoctorId;
                    existingPatient.WardId = patient.WardId;
                    existingPatient.IsActive = true;
                    existingPatient.Status = "Admitted";
                    existingPatient.DischargeDate = null;

                    // Add new address if provided
                    if (address != null)
                    {
                        existingPatient.Addresses.Add(address);
                    }

                    // Add new medical history if provided
                    if (medicalHistory != null)
                    {
                        medicalHistory.HistoryId = existingPatient.Id;
                        medicalHistory.CreatedOn = DateTime.Now;
                        _context.MedicalHistory.Add(medicalHistory);
                    }

                    _context.Update(existingPatient);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // New patient
                    patient.IsActive = true;
                    patient.Status = "Admitted";
                    patient.AdmissionDate = DateTime.Now;
                    patient.Addresses = address != null ? new List<Address> { address } : new List<Address>();

                    _context.Patients.Add(patient);
                    await _context.SaveChangesAsync();

                    if (medicalHistory != null)
                    {
                        medicalHistory.HistoryId = patient.Id;
                        medicalHistory.CreatedOn = DateTime.Now;
                        _context.MedicalHistory.Add(medicalHistory);
                        await _context.SaveChangesAsync();
                    }

                    existingPatient = patient; // For bed assignment
                }

                // Handle bed assignment safely
                if (BedId.HasValue)
                {
                    var bed = await _context.Beds.FindAsync(BedId.Value);
                    if (bed != null && !bed.IsOccupied)
                    {
                        bed.IsOccupied = true;
                        bed.PatientId = existingPatient.Id;
                        _context.Update(bed);

                        var ward = await _context.Ward.FindAsync(existingPatient.WardId);

                        // Create patient movement
                        var movement = new PatientMovement
                        {
                            PatientId = existingPatient.Id,
                            FromLocation = "Admission",
                            ToLocation = ward?.Name ?? $"Ward {existingPatient.WardId}",
                            ToWardId = existingPatient.WardId,
                            ToBedId = BedId.Value,
                            MovedAt = existingPatient.AdmissionDate,
                            Type = MovementType.Admission
                        };
                        _context.PatientMovement.Add(movement);
                        await _context.SaveChangesAsync();
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            // If model state fails, repopulate dropdowns for the view
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient?.DoctorId ?? Guid.Empty);
            ViewBag.Ward = new SelectList(_context.Ward, "WardId", "Name", patient?.WardId ?? 0);
            ViewBag.Beds = _context.Beds.Include(b => b.Ward).ToList();

            return View(patient ?? new Patient());
        }




        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null) return NotFound();

            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient.DoctorId);
            ViewBag.Ward = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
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
                    var existingPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (existingPatient == null)
                    {
                        return NotFound();
                    }

                    // Check if ward is being changed
                    if (existingPatient.WardId != patient.WardId)
                    {
                        // Create a transfer movement if ward is changing
                        var oldWard = await _context.Ward.FindAsync(existingPatient.WardId);
                        var newWard = await _context.Ward.FindAsync(patient.WardId);

                        var transferMovement = new PatientMovement
                        {
                            PatientId = existingPatient.Id,
                            FromLocation = oldWard?.Name ?? "Unknown Ward",
                            ToLocation = newWard?.Name ?? "Unknown Ward",
                            FromWardId = existingPatient.WardId,
                            ToWardId = patient.WardId,
                            MovedAt = DateTime.Now,
                            Type = MovementType.Transfer,
                            Notes = "Ward changed via edit"
                        };

                        _context.PatientMovement.Add(transferMovement);
                    }

                    // Update only the properties that are allowed to be edited
                    existingPatient.FirstName = patient.FirstName;
                    existingPatient.LastName = patient.LastName;
                    existingPatient.DoctorId = patient.DoctorId;
                    existingPatient.WardId = patient.WardId;

                    _context.Update(existingPatient);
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

            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient.DoctorId);
            ViewBag.Ward = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            return View(patient);
        }

        // GET: Patient/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Doctor)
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

        // POST: Patient/SoftDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient != null)
            {
                // Create discharge movement record BEFORE changing patient status
                var dischargeMovement = new PatientMovement
                {
                    PatientId = patient.Id,
                    FromLocation = patient.Ward?.Name ?? "Unknown Ward",
                    ToLocation = "Discharged",
                    FromWardId = patient.WardId,
                    MovedAt = DateTime.Now,
                    Type = MovementType.Discharge,
                    Notes = "Patient discharged"
                };

                _context.PatientMovement.Add(dischargeMovement);

                // Update patient status
                patient.IsActive = false;
                patient.Status = "Discharged";
                patient.DischargeDate = DateTime.Now;
                _context.Update(patient);

                // Free up bed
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

        // POST: Reactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        // GET: Patient/Reactivate/5
        public async Task<IActionResult> Reactivate(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Addresses)
                .Include(p => p.MedicalHistory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            
            var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
            if (currentBed != null)
            {
                currentBed.PatientId = null;
                currentBed.IsOccupied = false;
                _context.Update(currentBed);
                await _context.SaveChangesAsync();
            }

            
            TempData["ReactivatePatientId"] = patient.Id;

            
            return RedirectToAction("Create");
        }


        // GET: Search
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction(nameof(Index));

            var results = await _context.Patients
                .Where(p => p.IsActive &&
                            (p.FirstName + " " + p.LastName).Contains(query))
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View("Index", results);
        }

        
        // GET: RecycleBin
        public async Task<IActionResult> RecycleBin(string period = "day")
        {
            var dischargedPatients = await _context.Patients
                .Where(p => !p.IsActive)
                .Include(p => p.Ward)
                .ToListAsync();

            var today = DateTime.Today;

            // Filter by period
            if (period == "day")
            {
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue && p.DischargeDate.Value.Date == today)
                    .ToList();
            }
            else if (period == "week")
            {
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue && p.DischargeDate.Value.Date >= startOfWeek)
                    .ToList();
            }
            else if (period == "month")
            {
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue &&
                                p.DischargeDate.Value.Month == today.Month &&
                                p.DischargeDate.Value.Year == today.Year)
                    .ToList();
            }

            // Stats
            var totalToday = dischargedPatients.Count;
            var stays = dischargedPatients
                .Where(p => p.DischargeDate.HasValue)
                .Select(p => (p.DischargeDate.Value - p.AdmissionDate).TotalDays);

            double avgStay = stays.Any() ? Math.Round(stays.Average(), 1) : 0;

            ViewBag.TotalToday = totalToday;
            ViewBag.AvgStay = avgStay;
            ViewBag.Period = period;

            return View(dischargedPatients);
        }


        // GET: Ward Status for a patient
        public async Task<IActionResult> WardStatus(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .Include(p => p.PatientMovements.OrderByDescending(m => m.MovedAt))
                    .ThenInclude(m => m.ToWard)
                .Include(p => p.PatientMovements)
                    .ThenInclude(m => m.FromWard)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            // Load Ward for dropdowns
            ViewBag.Ward = await _context.Ward.ToListAsync();

            return View(patient);
        }

        // POST: Quick ward transfer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TransferToWard(int patientId, int ToLocationId, int? toBedId, string notes = "")
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null) return NotFound();

            var toWard = await _context.Ward.FindAsync(ToLocationId);

            // Create movement record
            var movement = new PatientMovement
            {
                PatientId = patientId,
                FromLocation = patient.Ward?.Name ?? "Unknown",
                ToLocation = toWard?.Name ?? "Unknown Ward",
                FromWardId = patient.WardId,
                ToWardId = ToLocationId,
                ToBedId = toBedId,
                MovedAt = DateTime.Now,
                Type = MovementType.Transfer,
                Notes = notes
            };

            // Handle bed changes
            if (toBedId.HasValue)
            {
                // Free up current bed
                var currentBed = await _context.Beds
                    .FirstOrDefaultAsync(b => b.PatientId == patientId);
                if (currentBed != null)
                {
                    currentBed.IsOccupied = false;
                    currentBed.PatientId = null;
                    _context.Update(currentBed);
                }

                // Assign new bed
                var newBed = await _context.Beds.FindAsync(toBedId);
                if (newBed != null)
                {
                    newBed.IsOccupied = true;
                    newBed.PatientId = patientId;
                    _context.Update(newBed);
                }
            }

            // Update patient's current ward
            patient.WardId = ToLocationId;

            _context.PatientMovement.Add(movement);
            _context.Update(patient);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(WardStatus), new { id = patientId });
        }

        //Changes done By Rembu 
        // GET: Patient/ReviewDischarge/5
        public async Task<IActionResult> ReviewDischarge(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .Include(p => p.DischargeInstructions)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        public async Task<IActionResult> DischargeQueue()
        {
            var patients = await _context.Patients
                .Where(p => p.Status == "ReadyForDischarge" && p.IsActive)
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View(patients);
        }

        // POST: Discharge patient (final check-out)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DischargePatient(int patientId, string notes = "")
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                //Changes Rembu included
                .Include(p => p.DischargeInstructions)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null) return NotFound();

            //Changes Rembu included
            //Ensure all discharge instructions exists
            var instructions = patient.DischargeInstructions;
            if (instructions == null || !instructions.Any())
            {
                ModelState.AddModelError("", "Discharge instructions are required before discharge.");
                return RedirectToAction(nameof(ReviewDischarge), new { id = patientId });
            }
            // Finalize instructions
            foreach (var di in instructions)
            {
                di.IsReviewedByAdmin = true;
                di.IsFinalized = true;
            }

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var movement = new PatientMovement
            {
                PatientId = patientId,
                FromLocation = patient.Ward?.Name ?? "Unknown Ward",
                ToLocation = "Discharged",
                FromWardId = patient.WardId,
                MovedAt = DateTime.Now,
                Type = MovementType.Discharge,
                Notes = notes,
				MovedById = Guid.TryParse(userId, out var guid) ? guid : Guid.Empty
			};

            // Frees up bed
            var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patientId);
            if (bed != null)
            {
                bed.IsOccupied = false;
                bed.PatientId = null;
                _context.Update(bed);
            }

            patient.IsActive = false;
            patient.Status = "Discharged";
            patient.DischargeDate = DateTime.Now;

            _context.PatientMovement.Add(movement);
            _context.Update(patient);
           
			await _context.SaveChangesAsync();
			TempData["SuccessMessage"] = "Patient successfully discharged.";
			return RedirectToAction("ReviewDischarge","Patient",new { id= patientId });
        }



        //this method enables a ward ward admin to dowload a pdf report for discharged patients
        public  IActionResult DownloadDischargeReport(int id)
        {
			        var patient = _context.Patients
	        .Include(p => p.Ward)
	        .FirstOrDefault(p => p.Id == id);

			var dischargeInstructions = _context.DischargeInstruction
				.Where(d => d.PatientId == id)
				.ToList();

			using (var ms = new MemoryStream())
			{
				var doc = new Document(PageSize.A4, 50, 50, 80, 50);
				PdfWriter.GetInstance(doc, ms).CloseStream = false;
				doc.Open();

				// ====== HEADER ======
				var headerTable = new PdfPTable(2) { WidthPercentage = 100 };
				headerTable.SetWidths(new float[] { 70f, 30f });

				// Left: logo
                string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
				//string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "img", "Logos", "transparentlogo.png");
				if (System.IO.File.Exists(logoPath))
				{
					var logo = iTextSharp.text.Image.GetInstance(logoPath);
					logo.ScaleToFit(100f, 60f);
					var logoCell = new PdfPCell(logo)
					{
						Border = Rectangle.NO_BORDER,
						HorizontalAlignment = Element.ALIGN_LEFT
					};
					headerTable.AddCell(logoCell);
				}
				else
				{
					headerTable.AddCell(new PdfPCell(new Phrase("Hospital Logo")) { Border = Rectangle.NO_BORDER });
				}

				// Right: date
				var dateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
					FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(0, 0, 0))))
				{
					Border = Rectangle.NO_BORDER,
					HorizontalAlignment = Element.ALIGN_RIGHT,
					VerticalAlignment = Element.ALIGN_TOP
				};
				headerTable.AddCell(dateCell);
				doc.Add(headerTable);
				doc.Add(new Paragraph("\n"));

				// ====== TITLE ======
				var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
				var title = new Paragraph("Discharge Instruction Report", titleFont)
				{
					Alignment = Element.ALIGN_CENTER
				};
				doc.Add(title);
				doc.Add(new Paragraph("\n"));

				// ====== PATIENT INFO CARD ======
				var infoTable = new PdfPTable(1)
				{
					WidthPercentage = 90,
					HorizontalAlignment = Element.ALIGN_CENTER
				};

				string infoText = $"Name: {patient.FirstName} {patient.LastName}\n" +
								  $"Gender: {patient.Gender}\n" +
								  $"Admission Date: {patient.AdmissionDate:dd MMM yyyy}\n" +
								  $"Ward: {patient.Ward?.Name ?? "N/A"}\n" +
								  $"Status: {patient.Status}";

				var infoCell = new PdfPCell(new Phrase(infoText,
					FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(0, 0, 0))))
				{
					Border = Rectangle.BOX,
					BorderColor = new BaseColor(139, 21, 56), // Maroon border
					Padding = 10,
					BackgroundColor = new BaseColor(248, 249, 250) // Light gray background
				};
				infoTable.AddCell(infoCell);
				doc.Add(infoTable);
				doc.Add(new Paragraph("\n"));

				// ====== DISCHARGE INSTRUCTIONS HEADER ======
				var sectionHeaderTable = new PdfPTable(1) { WidthPercentage = 100 };
				var headerCell = new PdfPCell(new Phrase("Discharge Instructions",
					FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0))))
				{
					BackgroundColor = new BaseColor(139, 21, 56), // Maroon
					Padding = 8,
					HorizontalAlignment = Element.ALIGN_LEFT,
					Border = Rectangle.NO_BORDER
				};
				sectionHeaderTable.AddCell(headerCell);
				doc.Add(sectionHeaderTable);
				doc.Add(new Paragraph(" "));

				// ====== INSTRUCTIONS TABLE ======
				var table = new PdfPTable(4) { WidthPercentage = 100 };
				table.SetWidths(new float[] { 40, 25, 20, 15 });

				// Headers
				string[] headers = { "Instructions", "Diagnosis", "Discharge Date", "Follow-Up" };
				foreach (var h in headers)
				{
					var cell = new PdfPCell(new Phrase(h,
						FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 0, 0))))
					{
						BackgroundColor = new BaseColor(245, 245, 245),
						Padding = 6,
						HorizontalAlignment = Element.ALIGN_CENTER
					};
					table.AddCell(cell);
				}

				// Rows
				Font rowFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0));
				foreach (var di in dischargeInstructions)
				{
					table.AddCell(new PdfPCell(new Phrase(di.Instructions ?? "—", rowFont)) { Padding = 5 });
					table.AddCell(new PdfPCell(new Phrase(di.DiagnosisSummary ?? "—", rowFont)) { Padding = 5 });
					table.AddCell(new PdfPCell(new Phrase(di.DischargeDate?.ToString("dd MMM yyyy") ?? "—", rowFont)) { Padding = 5 });
					table.AddCell(new PdfPCell(new Phrase(di.FollowUpDate?.ToString("dd MMM yyyy") ?? "—", rowFont)) { Padding = 5 });
				}

				doc.Add(table);
				doc.Add(new Paragraph("\n\n"));

				// ====== REPORT SCRIPT FOOTER ======
				var scriptTitle = new Paragraph("Report Script", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, new BaseColor(139, 21, 56)))
				{
					Alignment = Element.ALIGN_CENTER
				};
				doc.Add(scriptTitle);
				doc.Add(new Paragraph("This report summarizes the discharge instructions, diagnosis, and follow-up plan provided to the patient upon discharge.",
					FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0)))
				{
					Alignment = Element.ALIGN_CENTER
				});
				doc.Add(new Paragraph("\n"));

				// ====== FOOTER ======
				var footer = new Paragraph("Generated by Ward Management System", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)))
				{
					Alignment = Element.ALIGN_CENTER
				};
				doc.Add(footer);

				doc.Close();
				ms.Position = 0;
				return File(ms.ToArray(), "application/pdf", $"DischargeReport_{patient.FirstName}_{patient.LastName}.pdf");
			}

		}
	}
}
