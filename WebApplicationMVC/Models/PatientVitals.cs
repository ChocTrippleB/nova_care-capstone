using WebApplicationMVC.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models;

public class PatientVitals
{
    [Key]
    public int VitalsID { get; set; }
    //Patients Details like Firstname And lastname
    [Required]
    public int PatientID { get; set; }
    public virtual Patient Patient { get; set; }
    //Patients Temperature
    [Required]
    public int Temperature { get; set; }
    // Patient's Heart Beat
    [Required]
    public int HeartRate { get; set; }
    // Heart beats of the patient
    [Required]
    public int RaspiratoryRate { get; set; }

    // Blood pressure Divided In its simplest form
    [Required]
    public int SystolicBp { get; set; }

    [Required]
    public int DiastolicBp { get; set; }

    // Oxygen rotation in the body
    [Required]
    public int OxygenSaturation { get; set; }

    // Patient rates the pain they are feeling out of 10
    [Required]
    public int PainLevel { get; set; }

    // Sugar levels of a patient
    [Required]
    public int BloodGlueCose { get; set; }
    // Person Responsible for the taking of patients vitals( return Name)
    [Required]
    public Guid EmployeeID { get; set; }
    public virtual ApplicationUser Employee { get; set; }
}
