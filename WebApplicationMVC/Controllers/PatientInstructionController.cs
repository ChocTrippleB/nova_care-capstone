using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Threading.Tasks;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class PatientInstructionController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public PatientInstructionController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}
		
		// This method is to view the instructions of a specific visit
		public async Task<IActionResult> Index(int id)
		{
			var visit = await _context.PatientVisit
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == id);

			if (visit == null) return NotFound();

			var instructions = await _context.PatientInstruction
				.Where(i => i.VisitId == id && i.IsDeleted)
				.ToListAsync();

			var vm = new PatientView
			{
				Patient = visit.Patient,
				Visits = new List<PatientVisit> { visit }, // FIX: wrap visit in a list
				PatientInstructions = instructions
			};

			return View(vm); // Create this view next
		}


		//Get method for Create
		public async Task<IActionResult> Create(int visitId)
		{
			var visit = await _context.PatientVisit
				.FindAsync(visitId);
			if (visit == null)
				return NotFound();
			var vm = new PatientInstruction
			{
				VisitId = visitId,
				CreatedAt = DateTime.Now,
				Status = "Active"
			};
			return View(vm);
		}

		//Post method for Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(PatientInstruction instruction)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user == null)
			{
				ModelState.AddModelError("", "You must be logged in as a doctor.");
				return View(instruction);
			}
			//Assign the logged-in doctor to the instruction
			instruction.DoctorId = user.Id;

			//Remove validation for DoctorId since it's assigned automatically
			ModelState.Remove("Doctor");

			//Validate OtherDetails if Status is "Other"
			if (instruction.Category == "Other" && string.IsNullOrWhiteSpace(instruction.OtherDetails))
			{
				ModelState.AddModelError("OtherDetails", "Please provide details for 'Other' status.");
			}
			try
			{
				instruction.Id = 0; // Ensure EF Core treats this as a new entity
				instruction.CreatedAt = DateTime.Now;
				instruction.Status = "Active";

				_context.Add(instruction);
				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Instruction created successfully!.";
				return RedirectToAction("Index", "PatientInstruction", new { id = instruction.VisitId });
			

			}
			catch (DBConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}
			return View(instruction);
		}

		//Get method for Edit
		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if(id == null) 
				return NotFound();
			var instruction = await _context.PatientInstruction.
				FirstOrDefaultAsync(x => x.Id == id);
			if(instruction == null)
				return NotFound();

			var model = new PatientInstructionViewModel
			{
				Id = instruction.Id,
				VisitId = instruction.VisitId,
				InstructionText = instruction.InstructionText,
				Category = instruction.Category,
				OtherDetails = instruction.OtherDetails,
				Status = instruction.Status,
				CancellationReason = instruction.CancellationReason,
				ValidUntil = instruction.ValidUntil,
				
			};
			return View(model);
		}
		//Post method for Edit
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, PatientInstructionViewModel model)
		{
			
			if (id != model.Id)
				return NotFound();

			// Validate OtherDetails if Status is "Other"
			if (model.Category == "Other" && string.IsNullOrWhiteSpace(model.OtherDetails))
			{
				ModelState.AddModelError("OtherDetails", "Please provide details for 'Other' status.");
			}
			//Validate CancellationReason if Status is "Cancelled"
			if (model.Status == "Cancelled" && string.IsNullOrWhiteSpace(model.CancellationReason))
			{
				ModelState.AddModelError("CancellationReason", "Please provide a reason for cancellation.");
			}

			if (ModelState.IsValid)
			{
				try
				{
					// Fetch the existing instruction
					var instruction = await _context.PatientInstruction.FindAsync(id);
					if (instruction == null)
						return NotFound();

					// Update fields
					instruction.InstructionText = model.InstructionText;
					instruction.Category = model.Category;
					instruction.OtherDetails = model.OtherDetails;
					instruction.Status = model.Status;
					instruction.CancellationReason = model.CancellationReason;
					instruction.ValidUntil = model.ValidUntil;

					_context.Update(instruction);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "Instruction updated successfully!";
					return RedirectToAction("Index", "PatientInstruction", new { id = instruction.VisitId });
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.PatientInstruction.Any(i=>i.Id==model.Id))
						return NotFound();
					else
						throw;
				}
			}
			// If we got this far, something failed; redisplay form
			return View(model);
		}
		//Get method for Delete
		public async Task<IActionResult>Delete(int id)
		{
			
			var instruction = await _context.PatientInstruction.
				FirstOrDefaultAsync(i => i.Id==id && i.IsDeleted);
			
			if (instruction == null) 
				return NotFound();

			return View(instruction);
		}
		//Post method for Delete
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var instruction = await _context.PatientInstruction
				.FindAsync(id);
			if (instruction != null)
			{
				// Soft delete by setting IsDeleted to false
				instruction.IsDeleted = false;
				_context.Update(instruction);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Instruction deleted successfully!";
				
			}
			return RedirectToAction("Index", "PatientInstruction", new { id = instruction.VisitId });
		}
		
		

		
	}
}
