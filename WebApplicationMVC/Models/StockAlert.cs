using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class StockAlert
    {
        [Key]
        public int Id { get; set; }
        public int? WardMedicationId { get; set; }
        public WardMedication? WardMedication { get; set; }
        public int? WardConsumableId { get; set; }
        public WardConsumable? WardConsumable { get; set; }
        public int CurrentQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsResolved { get; set; } = false;
    }


}
