using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class StockRequestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
