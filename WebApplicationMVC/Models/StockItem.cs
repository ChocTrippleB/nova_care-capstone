namespace WebApplicationMVC.Models
{
    public class StockItem
    {
        public int Id { get; set; }
        public int WardConsumableId { get; set; }
        public WardConsumable WardConsumable { get; set; } = null!;
        public int Quantity { get; set; }
        public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public Guid PerformedById { get; set; } // FK to Employee who performed the transaction
        public ApplicationUser PerformedBy { get; set; } = null!; // Navigation to Employee who performed the transaction
    }
}
