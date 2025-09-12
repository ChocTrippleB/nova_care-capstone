using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplicationMVC.Data;

namespace WebApplicationMVC.Controllers.Kananelo
{
	public class LoggedUserController : Controller
	{
		private readonly AppDbContext app;
		private readonly UserManager<IdentityUser> userManager;

		public LoggedUserController(AppDbContext app, UserManager<IdentityUser> userManager)
		{
			this.app = app;
			this.userManager = userManager;
		}

		public async Task<IActionResult> IndexNurse()
		{
			// find the employee logged in so i can assign the last name to the dashboard
			var currentUser = await userManager.GetUserAsync(User);
			if (currentUser == null) return NotFound();
			var employee = app.Users.FirstOrDefault(e => e.Email == currentUser.Email);
			ViewBag.LastName = employee?.LastName;

			return View();
		}
		public async Task<IActionResult> IndexMatron()
		{
			// find the employee logged in so i can assign the last name to the dashboard
			var currentUser = await userManager.GetUserAsync(User);
			if (currentUser == null) return NotFound();
			var employee =  app.Users.FirstOrDefault(e => e.Email == currentUser.Email);
			ViewBag.LastName = employee?.LastName;

			return View();
		}
	}
}
