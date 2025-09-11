using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class Admission
    {
        [Key]
        public int AdmissionId { get; set; }

        [Required]
        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        [Required]
        [ForeignKey("AssignedDoctor")]
        public Guid DoctorId { get; set; }

        [Required]
        [ForeignKey("Bed")]
        public int BedId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string? ReasonForAdmission { get; set; }

        [StringLength(200)]
        public string? AdmittingDiagnosis { get; set; }

        // Navigation Properties
        public Patient Patient { get; set; } = null!;
        public ApplicationUser AssignedDoctor { get; set; } = null!;
        public Bed Bed { get; set; } = null!;
    }
}
        