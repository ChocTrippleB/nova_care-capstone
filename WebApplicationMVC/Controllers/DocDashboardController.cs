using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class DocDashboardController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public DocDashboardController(AppDbContext context,UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var model = new DashBoardViewModel
			{
				TotalPatients = await _context.Patients.CountAsync(),
				 ActivePatients = await _context.Patients.CountAsync(p => p.Status == "Admitted"),
				 DischargedPatients = await _context.Patients.CountAsync(p => p.Status == "Discharged"),



				ConfirmedVisits = _context.VisitSchedule.Count(v => v.status == "Confirmed"),
				ScheduledVisits = _context.VisitSchedule.Count(v => v.status == "Scheduled"),
				CompletedVisits = _context.VisitSchedule.Count(v => v.status == "Completed"),
				CancelledVisits = _context.VisitSchedule.Count(v => v.status == "Cancelled")
			};

			return View(model);
		}


	}
}
