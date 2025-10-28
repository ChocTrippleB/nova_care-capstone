using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class DischargeInstructionController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public DischargeInstructionController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		//Get all Patients list
		public async Task<IActionResult> Index()
		{
			var patients =  await _context.Patients
				.Where(p=>p.IsActive)
				.ToListAsync();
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
		//The Get method to display a specific Patient's details
		public async Task<IActionResult> Details(int id)
		{
			var patient = await _context.Patients
				.FirstOrDefaultAsync(p => p.Id == id);
			if (patient == null)
			{
				return NotFound();
			}
			var dischargeInstructions = await _context.DischargeInstruction
				.Where(di => di.PatientId == id && di.IsDeleted)
				.ToListAsync();
			var vm = new PatientView
			{
				Patient = patient,
				DischargeInstructions = dischargeInstructions
			};
			return View(vm);
		}
		// The Get method to display the form for creating a new Discharge Instruction
		public async Task<IActionResult> Create(int id, DateTime? date)
		{
			var patient = await _context.Patients.FindAsync(id);
			if (patient == null)
				return NotFound();

			var model = new DischargeInstruction
			{
				PatientId = patient.Id,
				DischargeDate = date ?? DateTime.Now,
				CreatedAt = DateTime.UtcNow
			};

			ViewBag.Patient = patient;
			return View(model);
		}
		// The Post method to handle the form submission for creating a new Discharge Instruction
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(DischargeInstruction instruction)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user == null)
			{
				ModelState.AddModelError("", "You must be logged in.");
				return View(instruction);
			}

			instruction.DoctorId = user.Id;

			//// Convert string user.Id to Guid for DoctorId assignment
			//if (Guid.TryParse(user.Id, out Guid doctorGuid))
			//{
			//	instruction.DoctorId = doctorGuid;
			//}
			//else
			//{
			//	ModelState.AddModelError("", "Invalid user ID format.");
			//	return View(instruction);
			//}

			ModelState.Remove("DoctorId"); // remove required check from binder
			instruction.CreatedAt = DateTime.Now;
			instruction.DischargeDate = DateTime.Now;
			try
			{
				instruction.Id = 0;
				_context.DischargeInstruction.Add(instruction);

				// Update patient status
				var patient = await _context.Patients.FindAsync(instruction.PatientId);
				if (patient != null)
				{
					patient.Status = "ReadyForDischarge";
				}

				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Discharge instruction successfully created!";
				return RedirectToAction("Details", "DischargeInstruction", new { id = instruction.PatientId });
			}
			catch (DBConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}

			//ViewBag.Patient = await _context.Patients.FindAsync(instruction.PatientId);
			return View(instruction);
		}
		//The get method to display the form for editing an existing Discharge Instruction
		public async Task<IActionResult> Edit(int id)
		{
			var instruction = await _context.DischargeInstruction
				.Include(di => di.Patient)
				.FirstOrDefaultAsync(di => di.Id == id && di.IsDeleted);

			if (instruction == null)
				return NotFound();

			//ViewBag.Patient = instruction.Patient;
			return View(instruction);
		}
		//The post method to handle the form submission for editing an existing Discharge Instruction
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, DischargeInstruction updatedInstruction)
		{
			if (id != updatedInstruction.Id)
				return NotFound();
			var existingInstruction = await _context.DischargeInstruction.FindAsync(id);
			if (existingInstruction == null || !existingInstruction.IsDeleted)
				return NotFound();
			
			try
			{
				existingInstruction.Instructions = updatedInstruction.Instructions;
				existingInstruction.DiagnosisSummary = updatedInstruction.DiagnosisSummary;
				existingInstruction.FollowUpDate = updatedInstruction.FollowUpDate;
				existingInstruction.DischargeDate = updatedInstruction.DischargeDate;
				await _context.SaveChangesAsync();
				TempData["SuccessMessage"] = "Discharge instruction successfully updated!";
				return RedirectToAction("Details", "DischargeInstruction", new { id = existingInstruction.PatientId });
			}
			catch (DBConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}
			//ViewBag.Patient = await _context.Patients.FindAsync(existingInstruction.PatientId);
			return View(updatedInstruction);
		}
		//The Get method to display the confirmation page for deleting a Discharge Instruction
		public async Task<IActionResult> Delete(int id)
		{
			var instruction = await _context.DischargeInstruction
				.Include(di => di.Patient)
				.FirstOrDefaultAsync(di => di.Id == id && di.IsDeleted);
			if (instruction == null)
				return NotFound();
			//ViewBag.Patient = instruction.Patient;
			return View(instruction);
		}
		//The Post method to handle the confirmation for deleting a Discharge Instruction
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SoftDelete(int id)
		{
			var instruction = await _context.DischargeInstruction.FindAsync(id);
			if (instruction != null)
			{
				// Soft delete by setting IsDeleted to false
				instruction.IsDeleted = false;
				_context.Update(instruction);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Discharge instruction successfully deleted!";
			}


			return RedirectToAction("Details", "DischargeInstruction", new { id = instruction.PatientId });
			
			//ViewBag.Patient = await _context.Patients.FindAsync(instruction.PatientId);
			return View(instruction);
		}
	}
}
