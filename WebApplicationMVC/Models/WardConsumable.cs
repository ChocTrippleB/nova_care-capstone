using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class WardConsumable
    {
        [Key]
        public int Id { get; set; }
        public int ConsumableId { get; set; }
        public Consumable Consumable { get; set; } = null!;

        public int WardId { get; set; }
        public Ward Ward { get; set; } = null!;

        public int Quantity { get; set; } = 0;
        public int ReorderLevel { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public ICollection<StockAlert> StockAlerts { get; set; } = new List<StockAlert>();
        public ICollection<StockRequest> StockRequests { get; set; } = new List<StockRequest>();
        public ICollection<StockTake> StockItems { get; set; } = new List<StockTake>();
        public ICollection<StockRequestItem> StockRequestItems { get; set; } = new List<StockRequestItem>();
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }
}
