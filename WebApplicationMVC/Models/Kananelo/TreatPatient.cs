using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace WebApplicationMVC.Models.Kananelo
{
    public class TreatPatient
    {
        [Key]
        public int TraementId { get; set; }
        [ForeignKey("Patient")]
        public int patienId { get; set; }

        [ForeignKey("ApplicationUser")]
        public Guid EmployeeID { get; set; }
        [Required]
        public string TreatmentType { get; set; }
        [Required]
        public DateOnly TreatmentDate { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }


    }
}
