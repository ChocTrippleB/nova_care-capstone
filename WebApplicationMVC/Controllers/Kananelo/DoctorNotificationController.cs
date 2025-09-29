using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Controllers.Kananelo
{
	public class DoctorNotificationController : Controller
	{
		private readonly AppDbContext app;
		private readonly UserManager<ApplicationUser> userManager;

		public DoctorNotificationController(AppDbContext app, UserManager<ApplicationUser> userManager)
		{
			this.app = app;
			this.userManager = userManager;
		}

		public async Task<IActionResult> NotificationIndex(int? wardId, int? patientID
			, Guid? employeeID, DateTime? FilterDate, bool? Emergency)
		{
			var data = app.AskForAssistance.Include(e => e.ApplicationUser).Include(p => p.Patient)
				.Include(w => w.Ward).AsQueryable();

			if (wardId.HasValue)
			{
				data = data.Where(w => w.WardId == wardId.Value);
			}
			if (patientID.HasValue)
			{
				data = data.Where(p => p.PatientId == patientID.Value);
			}
			if (employeeID.HasValue)
			{
				data = data.Where(e => e.EmployeeID == employeeID.Value);
			}
			if (FilterDate.HasValue)
			{
				data = data.Where(d => d.CreatedAt.Date == FilterDate.Value.Date);
			}

			if (Emergency.HasValue)
			{
				data = data.Where(m => m.IsEmergency == Emergency.Value);
			}

			//emergencies
			var emergencyvalues = new SelectList(new List<object>
			{
				new { Value = "true", Text = "Emergency" },
				new { Value = "false", Text = "Non-Emergency" }
			}, "Value", "Text", Emergency.HasValue ? Emergency.Value.ToString().ToLower() : ""
			);
			ViewBag.emergency = emergencyvalues;
			ViewBag.patients = new SelectList(app.Patients, "PatientId", "LastName", patientID);
			ViewBag.employees = new SelectList(app.Users, "Id", "LastName", employeeID);
			ViewBag.ward = new SelectList(app.Ward, "WardId", "Name", wardId);
			//var data = await app.Notifications.Include(e => e.Employee).Include(p => p.Patient)
			//	.Include(w => w.Ward)
			//	.OrderByDescending(c=> c.CreatedAt).ToListAsync();
			return View(data.ToList());
		}

		public async Task<IActionResult> SendNotification()
		{
			var useremail = await userManager.GetUserAsync(User);
			if (useremail == null) { return NotFound("User Not found"); }
			var data = await app.Users.FirstOrDefaultAsync(e => e.Email == useremail.Email);
			if (data == null)
			{
				return NotFound();
			}
			//Suposedly get the role of a user using ID
			var Roles = await app.Roles.FindAsync(data);
			if (Roles == null)
			{
				return NotFound();
			}
			ViewBag.EmployeeID = data.Id;
			ViewBag.Employee = $"{Roles.Name} {data.LastName}";

			//returns the first and last name of the patient combined into 1 
			var listPatients = app.Patients.Select(p => new SelectListItem
			{
				Value = p.Id.ToString(),
				Text = p.FirstName + " " + p.LastName
			}).ToList();
			ViewBag.Patient = listPatients;

			ViewBag.Wards = new SelectList(app.Ward.ToList(), "WardId", "Name");
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> SendNotification(DoctorNotifications notifications)
		{
			var useremail = await userManager.GetUserAsync(User);
			if (useremail == null) { return NotFound("User Not found"); }
			var roles = await userManager.GetRolesAsync(useremail);

			var patient = await app.Patients.Include(w => w.Ward).FirstOrDefaultAsync(p => p.Id == notifications.PatientId);
			if (patient == null) { return NotFound("Patient not found"); }
			try
			{
				notifications.WardId = patient.WardId;
				notifications.CreatedAt = DateTime.Now;

				app.AskForAssistance.Add(notifications);
				await app.SaveChangesAsync();
				if (roles.Contains("Nurse"))
				{
					return RedirectToAction("IndexNurse", "User");
				}
				else if (roles.Contains("Matron"))
				{
					return RedirectToAction("IndexMatron", "User");
				}
				else
				{
					return RedirectToAction(nameof(SendNotification));
				}
			}
			catch (DbUpdateConcurrencyException)
			{
				throw;
			}
		}
	}
}
