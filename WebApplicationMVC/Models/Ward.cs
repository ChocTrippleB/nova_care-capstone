using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class Ward
    {
        [Key]
        public int WardId { get; set; }
        public string Name { get; set; } = null!;


        //Bed counts
        public int TotalBeds { get; set; }
        public int AvailableBeds { get; set; }
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
        
        public ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
        public ICollection<WardConsumable> WardConsumables { get; set; } = new List<WardConsumable>();

        //Kananelo
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();

    }
}
