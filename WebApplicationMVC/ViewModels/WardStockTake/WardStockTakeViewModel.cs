using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels.WardStockTake
{
    public class WardStockTakeViewModel
    {
        public int WardId { get; set; }
        public DateTime StockTakeDate { get; set; } = DateTime.Now;
        public List<WardStockTakeItem> Items { get; set; } = new List<WardStockTakeItem>();
    }

    public class WardStockTakeItem
    {
        public int WardConsumableId { get; set; }
        public int SystemQuantity { get; set; }
        public int CountedQuantity { get; set; }
        public string? Remarks { get; set; }
    }

}
