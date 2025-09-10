using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class WardConsumablesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
