using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
    public class StockRequestViewModel
    {
        public List<StockRequestItem> Items { get; set; } = new List<StockRequestItem>();
    }
}
