using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class ScriptManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
