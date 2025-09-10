using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string? ContactNumber { get; set; }
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? WardId { get; set; }
        public Ward? Ward { get; set; } // optional: navigation to Ward
        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual List<Address>? Addresses { get; set; }
        public ICollection<PatientVisit>? PatientVisits { get; set; }
        public ICollection<Prescription>? Prescriptions { get; set; }
        public ICollection<TreatPatient>? TreatPatients { get; set; }
    }
}
