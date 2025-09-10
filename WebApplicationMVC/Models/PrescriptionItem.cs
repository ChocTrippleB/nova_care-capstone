using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; } // FK to Prescription
        public int MedicationId { get; set; }
        public string Frequency { get; set; } // e.g., "Twice a day", "Once a week"
        public string Duration { get; set; } // e.g., "7 days", "2 weeks"

        // Navigation properties
        public virtual Prescription Prescription { get; set; } // Navigation to Prescription
        public virtual Medication Medication { get; set; } = null!; // Navigation to Medication
        public ICollection<DispenseRecord> DispenseRecords { get; set; } = new List<DispenseRecord>();

        //Kananelo
        public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; }
    }
}
