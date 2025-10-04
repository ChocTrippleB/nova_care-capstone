using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System.Data;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class VisitScheduleController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public VisitScheduleController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		//Display list of Patients list
		public async Task<IActionResult> Index()
		{
			var patients = await _context.Patients.ToListAsync();
			return View(patients);
		}

		//Search for a specific Patient by their first or last name
		public async Task<IActionResult> Search(string query)
		{
			if (string.IsNullOrEmpty(query))
			{
				return RedirectToAction("Index");
			}
			var patients = await _context.Patients
				.Where(p => p.FirstName.Contains(query) || p.LastName.Contains(query))
				.ToListAsync();
			return View("Index", patients);
		}

		//View the details of a specific Patient
		public async Task<IActionResult> Details(int id)
		{
			var patient = await _context.Patients
				.FirstOrDefaultAsync(p => p.Id == id);
			if (patient == null)
			{
				return NotFound();
			}
			var visitSchedules = await _context.VisitSchedule
				.Where(vs => vs.PatientId == id && vs.IsDeleted)
				//.Include(vs => vs.Patient)
				//.OrderByDescending(vs => vs.ScheduledDate)
				.ToListAsync();
			var vm = new PatientView
			{
				Patient = patient,
				VisitSchedules = visitSchedules
			};
			return View(vm);
		}

		//It displays a calendar view for scheduling a new visit for a specific patient
		public IActionResult Calendar(int id)
		{
			var vm = new CalendarView
			{
				PatientId = id,
				Year = DateTime.Now.Year,
				Month = DateTime.Now.Month,
				Today = DateTime.Now
			};
			return View(vm);
		}

		//It Gets the visit details from the Details and populates the calendar view
		[HttpGet]
		public async Task<IActionResult> GetSchedule(int id)
		{
					var schedules = await _context.VisitSchedule
			.Where(vs => vs.PatientId == id && vs.IsDeleted)
			.Select(vs => new
			{
				id = vs.Id,
				title = $"{vs.status} Visit ({vs.Duration})",
				start = vs.ScheduledDate.ToString("yyyy-MM-ddTHH:mm:ss"),
				end = vs.ScheduledDate.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ss"),
				color = vs.status == "Confirmed" ? "#198754" :
						vs.status == "InProgress" ? "#ffc107" :
						vs.status == "Completed" ? "#0d6efd" :
						vs.status == "Cancelled" ? "#dc3545" : "#6c757d",
				extendedProps = new
				{
					reason = vs.Reason,
					status = vs.status,
					duration = vs.Duration
				}
			})
			.ToListAsync(); 
			return Json(schedules);
		}
		//It Gets the create form 
		public async Task<IActionResult> Create(int id, DateTime? date)
		{
			var patient = await _context.Patients.FindAsync(id);
			if (patient == null)
				return NotFound();

			var model = new VisitSchedule
			{
				PatientId = patient.Id,
				ScheduledDate = date ?? DateTime.Now
			};

			ViewBag.Patient = patient;

			return View(model);
		}
		//The post method for create 

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(VisitSchedule schedule)
		{
			// 🔍 Debug line to inspect incoming Id
			//Console.WriteLine($"Incoming VisitSchedule.Id: {schedule.Id}");

			var user = await _userManager.GetUserAsync(User);
			if (user == null)
			{
				ModelState.AddModelError("", "You must be logged in.");
				return View(schedule);
			}

			// Convert string user.Id to Guid for DoctorId assignment
			if (Guid.TryParse(user.Id.ToString(), out Guid doctorGuid))
			{
				schedule.DoctorId = doctorGuid;
			}
			else
			{
				ModelState.AddModelError("", "Invalid user ID format.");
				return View(schedule);
			}

			ModelState.Remove("DoctorId"); // remove required check from binder/ validation

			try
			{
				schedule.Id = 0;
				schedule.status = "Confirmed"; // or "Scheduled"
				_context.Add(schedule);
				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Patient appointment has successfully scheduled!";
				return RedirectToAction("Details", "VisitSchedule", new { id = schedule.PatientId });
			}
			catch (DBConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}

			ViewBag.Patient = await _context.Patients.FindAsync(schedule.PatientId);
			return View(schedule);
		}

		// GET: VisitSchedule/Edit/5
		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null)
				return NotFound();

			var schedule = await _context.VisitSchedule
				.FirstOrDefaultAsync(e => e.Id == id);

			if (schedule == null)
				return NotFound();

			var vm = new VisitScheduleViewModel
			{
				Id = schedule.Id,
				PatientId = schedule.PatientId,
				ScheduledDate = schedule.ScheduledDate,
				Reason = schedule.Reason,
				Duration= schedule.Duration,
				status=schedule.status
			};

			return View(vm);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, VisitScheduleViewModel vm)
		{
			if (id != vm.Id)
				return NotFound();

			// Validate cancellation reason before checking ModelState
			if (vm.status == "Cancelled" && string.IsNullOrWhiteSpace(vm.CancellationReason))
			{
				ModelState.AddModelError("CancellationReason", "Please provide a reason for cancellation.");
			}

			if (ModelState.IsValid)
			{
				try
				{
					var schedule = await _context.VisitSchedule.FindAsync(id);
					if (schedule == null)
						return NotFound();

					// Update properties
					schedule.PatientId = vm.PatientId;
					schedule.ScheduleType = vm.ScheduleType;
					schedule.ScheduledDate = vm.ScheduledDate;
					schedule.Reason = vm.Reason;
					schedule.Duration = vm.Duration;
					schedule.status = vm.status;
					schedule.CancellationReason = vm.status == "Cancelled" ? vm.CancellationReason : null;

					_context.Update(schedule);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "Schedule updated successfully!";
					return RedirectToAction("Details", "VisitSchedule", new { id = vm.PatientId });
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.VisitSchedule.Any(e => e.Id == vm.Id))
						return NotFound();
					else
						throw;
				}
			}

			// If validation fails, return to view
			return View(vm);
		}

		//Get method for Delete
		public async Task<IActionResult> Delete(int id)
		{
			var schedule = await _context.VisitSchedule
				.Include(vs => vs.Patient)
				.FirstOrDefaultAsync(vs => vs.Id == id && vs.IsDeleted);
			if (schedule == null)
				return NotFound();

			//Map the entity to ViewModel
			var model = new VisitScheduleViewModel
			{
				Id = schedule.Id,
				PatientId = schedule.PatientId,
				ScheduledDate = schedule.ScheduledDate,
				Reason = schedule.Reason,
				//IsCompleted = schedule.IsCompleted
			};
			return View(model);
		}

		//Post method for Delete
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var schedule = await _context.VisitSchedule.FindAsync(id);
			if (schedule != null)
			{
				//Soft delete
				schedule.IsDeleted = false;
				_context.Update(schedule);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Schedule deleted successfully!";
			}

			//Redirect to Details of the patient
			return RedirectToAction("Details", "VisitSchedule", new { id = schedule.PatientId });
		}

		public async Task<IActionResult> DownloadPdf(int id)
		{
			var patient = await _context.VisitSchedule
				.Include(p => p.Patient)
				.FirstOrDefaultAsync(p => p.Id == id);


			if (patient == null)
				return NotFound();


			//// Generate PDF logic here (using a library like iTextSharp, PdfSharp, etc.)
			//// For demonstration, we'll return a simple text file as a placeholder
			//var pdfContent = $"Patient: {patient.FirstName} {patient.LastName}\n\nAppointments:\n";
			//foreach (var appt in patient.Appointment)
			//{
			//	pdfContent += $"- {appt.AppointmentType} on {appt.AppointmentDate.ToString("g")} (Status: {appt.Status})\n";
			//}
			//var byteArray = System.Text.Encoding.UTF8.GetBytes(pdfContent);
			//var stream = new MemoryStream(byteArray);
			//return File(stream, "application/pdf", $"Patient_{patient.PatientId}_Appointments.pdf");

			//Create a memory stream to hold the PDF data
			using (var ms = new MemoryStream())
			{
				//Create a new document object 
				Document document = new Document(PageSize.A4);

				//Create a Pdf`Writer instance to write to the memory stream
				PdfWriter.GetInstance(document, ms);

				//open the document for writing
				document.Open();

				//Add content to the PDF document
				document.Add(new Paragraph($" Appointment Report for: {patient.Patient.FirstName} {patient.Patient.LastName}"));
				document.Add(new Paragraph($"Date: {patient.ScheduledDate:dd-MM-yyyy}"));
				document.Add(new Paragraph($"Time: {patient.ScheduledDate:hh:mm tt}"));
				document.Add(new Paragraph($"Status: {patient.Reason}"));
				document.Add(new Paragraph($"Notes: {patient.Duration}"));
				document.Add(new Paragraph($"Status: {patient.status}"));

				//Close the document
				document.Close();

				//Convert the memory stream to a byte array and return as a file download
				byte[] fileBytes = ms.ToArray();
				return File(fileBytes, "application/pdf", $"Appointment_{patient.Patient.FullName}.pdf");
			}

		}
	}
}
