using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class Consumable
    {
        [Key]
        public int Id { get; set; }                 // FK to Ward
        [Required]
        public string Name { get; set; }       // e.g. "Gloves", "IV Bag"
        public string Description { get; set; }  // e.g. "Sterile latex gloves", "500ml IV saline bag"
        public string UnitOfMeasure { get; set; }               // e.g. "box", "pack", "unit"
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<WardConsumable> WardConsumables { get; set; } = new List<WardConsumable>();
    }
}
