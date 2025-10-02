using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class SupplierOrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SupplierOrderId { get; set; }
        public SupplierOrder SupplierOrder { get; set; }

        [Required]
        public int ConsumableId { get; set; }
        public Consumable Consumable { get; set; }

        public int Quantity { get; set; }
    }
}