
using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class Ward
    {
        [Key]
        public int WardId { get; set; }
        public string Name { get; set; } = null!;

        public int TotalBeds => Beds.Count;
        public int AvailableBeds => Beds.Count(b => !b.IsOccupied);

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();

        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
        
        public ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
        public ICollection<WardConsumable> Consumables { get; set; } = new List<WardConsumable>();
        public ICollection<WardMedication> Medications { get; set; } = new List<WardMedication>();


        //Kananelo
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();
        public virtual ICollection<DoctorNotifications> DoctorNotifications { get; set; } = new List<DoctorNotifications>();

    }
}
