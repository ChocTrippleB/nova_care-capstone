using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class PatientMovement
    {
        [Key]
        public int PatientMovementId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; } = null!;

        [Required, StringLength(100)]
        [Display(Name = "From Location")]
        public int FromLocationId { get; set; }
        public virtual Ward? FromLocation { get; set; } = null!;

        [Required, StringLength(100)]
        [Display(Name = "To Location")]
        public int? ToLocationId { get; set; }
        public virtual Ward? ToLocation { get; set; }

        [Required]
        [Display(Name = "Date & Time Moved")]
        public DateTime MovedAt { get; set; } = DateTime.Now;

        public Guid MovedById { get; set; }
        public virtual ApplicationUser? MovedBy { get; set; }

    }
}
