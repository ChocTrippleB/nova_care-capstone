using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers.Kananelo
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
				.Where(p => p.VisitId == visitId)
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
	}
}
