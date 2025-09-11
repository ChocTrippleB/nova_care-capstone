using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace WebApplicationMVC.Models.Kananelo
{
    public class TreatPatient
    {
        [Key]
        public int TreatmentId { get; set; }
        [ForeignKey("Patient")]
        public int patienId { get; set; }
        [Required]
        [ForeignKey("ApplicationUser")]
        public Guid EmployeeID { get; set; }
        [Required]
        [ForeignKey("Role")]
        public Guid RoleId { get; set; }
        [Required]
        public string TreatmentType { get; set; }
        [Required]
        public DateOnly TreatmentDate { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }

        //Test role
        public virtual ApplicationRole Role { get; set; }


    }
}
