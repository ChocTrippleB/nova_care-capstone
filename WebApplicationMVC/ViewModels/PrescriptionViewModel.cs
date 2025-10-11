using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
    public class PrescriptionCreateViewModel
    {
        public int PatientId { get; set; }
        public string? Notes { get; set; }

        public Patient Patient { get; set; } = null!;
        public List<WebApplicationMVC.Models.WardMedication> WardMedications { get; set; } = new();
        public List<WebApplicationMVC.Models.WardConsumable> WardConsumables { get; set; } = new();

        public List<PrescriptionItemInput> Items { get; set; } = new();
    }

    public class PrescriptionItemInput
    {
        public string Type { get; set; } = ""; // "Medication" or "Consumable"
        public int ItemId { get; set; }
        public string Frequency { get; set; } = "";
        public string Duration { get; set; } = "";
    }

}
