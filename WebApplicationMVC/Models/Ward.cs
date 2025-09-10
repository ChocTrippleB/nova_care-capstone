using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class Ward
    {
        [Key]
        public int WardId { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
        public ICollection<ApplicationUser> Employee { get; set; } = new List<ApplicationUser>();
        
        public ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
        public ICollection<WardConsumable> WardConsumables { get; set; } = new List<WardConsumable>();

    }
}
