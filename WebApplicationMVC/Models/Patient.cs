using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;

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
        //patient identification number
        [StringLength(13)]
		public string? IDNo { get; set; }
		[DataType(DataType.PhoneNumber)]
        public string? ContactNumber { get; set; }
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public string Status { get; set; } // "Admitted", "ReadyForDischarge", "Discharged"

        [Required, ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        public ApplicationUser? Doctor { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Admission Date")]
        public DateTime AdmissionDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Discharge Date")]
        public DateTime? DischargeDate { get; set; }


        public int WardId { get; set; }
        public Ward Ward { get; set; } = null!; // optional: navigation to Ward
        public bool IsActive { get; set; } = true;


        [Display(Name = "Taking Medication?")]
        public bool IsTakingMedication { get; set; }

        [Display(Name = "Medication Details")]
        [StringLength(255)]
        public string? MedicationName { get; set; }
        //public string? IdNo { get; set; } seyt to ID NUMBER
        //[Display(Name = "ID Number")]
        public MedicalHistory? MedicalHistory { get; set; }




        public ICollection<PatientMovement> PatientMovements { get; set; } = new List<PatientMovement>();

        // Navigation
        public virtual List<Address>? Addresses { get; set; }
        public ICollection<PatientVisit>? PatientVisits { get; set; }
        public ICollection<Prescription>? Prescriptions { get; set; }
        public ICollection<Admission>? Admissions { get; set; }
        public ICollection<DischargeInstruction>? DischargeInstructions { get; set; }
        public ICollection<MedicalHistory>? medicalHistories { get; set; }

        public ICollection<VisitSchedule>? VisitSchedules { get; set; }

        //Kananelo
        public virtual ICollection<TreatPatient> TreatPatients { get; set; } = new List<TreatPatient>();
        public virtual ICollection<PatientVitals> PatientVitals { get; set; } = new List<PatientVitals>();
        public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();
        public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
        public virtual ICollection<DoctorNotifications> DoctorNotifications { get; set; } = new List<DoctorNotifications>();
    }
}
