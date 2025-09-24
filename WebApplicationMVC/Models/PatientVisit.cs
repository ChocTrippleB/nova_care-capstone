using System;
using System.Collections.Generic;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class PatientVisit
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime VisitDate { get; set; }
    public string? VisitType { get; set; }
    public string? Notes { get; set; }
    public bool? IsFollowUp { get; set; }
    public bool IsDeleted = true;

    public virtual ApplicationUser Doctor { get; set; } = null!;
    public virtual Patient Patient { get; set; } = null!;
    public virtual ICollection<PatientInstruction> PatientInstructions { get; set; } = new List<PatientInstruction>();
    public virtual ICollection<VisitProcedure> VisitProcedures { get; set; } = new List<VisitProcedure>();
}
