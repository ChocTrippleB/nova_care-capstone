using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class Bed
    {
        [Key]
        public int BedId { get; set; }

        [Required]
        public int WardId { get; set; }
        public Ward Ward { get; set; } = null!;

        public bool IsOccupied{ get; set; } = false;
        //bed can be empty hence nullable
        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        [NotMapped]
        public bool IsAvailable => !IsOccupied;
    }
}
