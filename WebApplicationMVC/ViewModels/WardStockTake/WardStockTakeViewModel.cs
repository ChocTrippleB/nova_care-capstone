using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels.WardtockTake
{
    public class WardtockTakeViewModel
    {
        public int WardId { get; set; }
        public DateTime StockTakeDate { get; set; } = DateTime.Now;
        public List<WardtockTakeItem> Items { get; set; } = new List<WardtockTakeItem>();
    }

    public class WardtockTakeItem
    {
        public int WardConsumableId { get; set; }
        public int SystemQuantity { get; set; }
        public int CountedQuantity { get; set; }
        public string? Remarks { get; set; }
    }

}
