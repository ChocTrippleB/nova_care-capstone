using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ConsumableId { get; set; }
        public Consumable Consumable { get; set; }

        public int Quantity { get; set; }
    }
}
