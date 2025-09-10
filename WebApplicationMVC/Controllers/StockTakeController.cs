using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class StockTakeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
