using System;
using System.Collections.Generic;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models;

public partial class PatientInstruction
{
    public int Id { get; set; }

    public int VisitId { get; set; }

    public string InstructionText { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? ValidUntil { get; set; }

    public virtual PatientVisit Visit { get; set; } = null!;

    //Kananelo
    public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
}
