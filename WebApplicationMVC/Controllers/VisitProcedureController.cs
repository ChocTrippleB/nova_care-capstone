using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class VisitProcedureController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public VisitProcedureController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index(int id)
		{
			var visit = await _context.PatientVisit
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == id);

			if (visit == null) return NotFound();

			var procedures = await _context.VisitProcedure
			.Where(p => p.VisitId == id && p.IsDeleted)
			.ToListAsync();

			var vm = new VisitProcedureViewModel
			{
				VisitId = visit.Id,  // or visit.VisitId
				PatientId = visit.Patient.Id,
				PatientName = $"{visit.Patient.FirstName} {visit.Patient.LastName}",
				VisitDate = visit.VisitDate,
				Procedures = await _context.VisitProcedure
		   .Where(p => p.VisitId == id && p.IsDeleted)
		   .ToListAsync()
			};

			return View(vm);
		}



		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateProcedure(VisitProcedureViewModel model)
		{
			//if (!ModelState.IsValid)
			//{
			//	// Return back to same view with validation errors
			//	return RedirectToAction("Index", new { id = model.VisitId });
			//}

			if (!ModelState.IsValid)
			{
				return View(model);
			}



			if (model.ProceduralName == "Other" && string.IsNullOrWhiteSpace(model.CustomProcedureName))
			{
				ModelState.AddModelError("CustomProcedureName", "Please specify the custom procedure name.");
				return RedirectToAction("Index", new { id = model.VisitId });
			}

			var user = await _userManager.GetUserAsync(User);

			var procedure = new VisitProcedure
			{
				VisitId = model.VisitId,
				ProceduralName = model.ProceduralName,
				CustomProcedureName = model.ProceduralName == "Other" ? model.CustomProcedureName : null,
				Details = model.Details,
				TimePerformed = DateTime.Now,
				ApplicationUserId = user?.Id
			};

			_context.VisitProcedure.Add(procedure);
			await _context.SaveChangesAsync();

			TempData["SuccessMessage"] = "Procedure added successfully!";
			return RedirectToAction("Index", new { id = model.VisitId });
		}


		public async Task<IActionResult> Edit(int id)
		{
			var procedure = await _context.VisitProcedure.FindAsync(id);
			if (procedure == null) return NotFound();

			return View(procedure);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, VisitProcedure model)
		{
			var procedure = await _context.VisitProcedure.FindAsync(id);
			if (procedure == null) return NotFound();

			if (model.ProceduralName == "Other" && string.IsNullOrWhiteSpace(model.CustomProcedureName))
			{
				ModelState.AddModelError("CustomProcedureName", "Please specify the custom procedure name.");
				return RedirectToAction("Index", new { id = model.VisitId });
			}

			procedure.ProceduralName = model.ProceduralName;
			procedure.Details = model.Details;
			procedure.TimePerformed = model.TimePerformed;

			await _context.SaveChangesAsync();
			TempData["SuccessMessage"] = "Procedure updated successfully!";
			return RedirectToAction("Index", new { id = model.VisitId });
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var procedure = await _context.VisitProcedure.FindAsync(id);
			if (procedure != null)
			{
				procedure.IsDeleted = false;
				_context.VisitProcedure.Update(procedure);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Visit Procedure successfully deleted!";
			}
			
			return RedirectToAction("Index", new { id = procedure.VisitId });
		}
	}
}
