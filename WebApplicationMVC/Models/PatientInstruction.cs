using System;
using System.Collections.Generic;

namespace WebApplicationMVC.Models;

public partial class PatientInstruction
{
    public int Id { get; set; }

    public int VisitId { get; set; }

    public string InstructionText { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? ValidUntil { get; set; }

    public virtual PatientVisit Visit { get; set; } = null!;
}
