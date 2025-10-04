using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class DocDashboardController : Controller
	{
		private readonly AppDbContext _context;
		public DocDashboardController(AppDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var model = new DashBoardViewModel
			{
				TotalPatients = await _context.Patients.CountAsync(),
				TotalSchedules = await _context.VisitSchedule.CountAsync(),
				//CompletedSchedules = await _context.VisitSchedule.CountAsync(v => v.IsCompleted == true),
				//PendingSchedules = await _context.VisitSchedule.CountAsync(v => v.IsCompleted == false || v.IsCompleted == null),
				Prescriptions = await _context.Prescription.CountAsync(),   // assuming you have this table
				DischargedPatients = await _context.DischargeInstruction.CountAsync() // assuming you have this table
			};

			return View(model);
		}
	}
}
