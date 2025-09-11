using Microsoft.AspNetCore.Identity;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        // Extended property
        public string? Description { get; set; }
        public bool IsActive { get; set; }


        //Audit Columns
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

        //Kananelo Test Roles
        public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; }
        public virtual ICollection<AdministerMedication> AdministerMedications { get; set; }
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; }

        public virtual ICollection<PatientVitals> PatientVitals { get; set; }
        public virtual ICollection<TreatPatient> TreatPatients { get; set; }
    }
}
