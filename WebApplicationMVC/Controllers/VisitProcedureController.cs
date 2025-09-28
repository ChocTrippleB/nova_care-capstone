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

		public VisitProcedureController(AppDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index(int visitId)
		{
			var visit = await _context.PatientVisit
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == visitId);

			if (visit == null) return NotFound();

			var procedures = await _context.VisitProcedure
			.Where(p => p.VisitId == visitId && p.IsDeleted)
			.ToListAsync();

			var vm = new VisitProcedureViewModel
			{
				VisitId = visitId,
				PatientName = $"{visit.Patient.FirstName} {visit.Patient.LastName}",
				VisitDate = visit.VisitDate,
				Procedures = procedures
			};

			return View(vm);
		}



		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateProcedure(VisitProcedure model)
		{
			if (!ModelState.IsValid)
			{
				// Optionally return to the same view with error
				return RedirectToAction("Index", new { visitId = model.VisitId });
			}

			_context.VisitProcedure.Add(model);
			await _context.SaveChangesAsync();
			TempData["Success"] = "Procedure added successfully!";
			return RedirectToAction("Index", new { visitId = model.VisitId });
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

			procedure.ProcedureType = model.ProcedureType;
			procedure.Details = model.Details;
			procedure.TimePerformed = model.TimePerformed;

			await _context.SaveChangesAsync();
			TempData["Success"] = "Procedure updated successfully!";
			return RedirectToAction("Index", new { visitId = model.VisitId });
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var procedure = await _context.VisitProcedure.FindAsync(id);
			if (procedure == null) return NotFound();

			procedure.IsDeleted = false;
			await _context.SaveChangesAsync();

			return RedirectToAction("Index", new { visitId = procedure.VisitId });
		}
	}
}
