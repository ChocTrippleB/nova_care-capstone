using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace WebApplicationMVC.Models
{
    public class TreatPatient
    {
        [Key]
        public int TraementId { get; set; }
        [ForeignKey("Patient")]
        public int patienId { get; set; }

        [ForeignKey("Nurse")]
        public Guid NurseId { get; set; }
        [Required]
        public String TreatmentType { get; set; }
        [Required]
        public DateOnly TreatmentDate { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual ApplicationUser Nurse { get; set; }


    }
}
