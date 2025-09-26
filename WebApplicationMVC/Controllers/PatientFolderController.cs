using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Controllers
{
	public class PatientFolderController : Controller
	{
		private readonly AppDbContext _context;

		public PatientFolderController(AppDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var folder = await _context.Patients
				.ToListAsync();
			return View(folder);
		}

		//This method search for Patients in the database
		public async Task<IActionResult>Search (string query)
		{
			var filterePatients= await _context.Patients
				                .Where(p=>p.FirstName.Contains(query)
								|| p.LastName.Contains(query)).
								ToListAsync();
			return View("Index",filterePatients);

		}

		public async Task<IActionResult>Details(int id)
		{
			var patient = await _context.Patients
				.Include(p=>p.medicalHistories)
				.Include(p=>p.TreatPatients)
				.Include(p=>p.PatientVitals)
				.Include(p=>p.Admissions)
				.Include(p=>p.DischargeInstructions)
				.FirstOrDefaultAsync(p=>p.Id==id);

			if(patient==null)
				{
				return NotFound();
			}
			return View(patient);
		}
	}
}
