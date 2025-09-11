using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class Medication
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? DosageForm { get; set; } // e.g., "Tablet", "Syrup", "Injection"
        public int? Strength { get; set; } // e.g., "500mg", "10ml"
        public bool IsDiscontinued { get; set; } = false;

        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();

        //Kananelo
        public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();
    }
}
