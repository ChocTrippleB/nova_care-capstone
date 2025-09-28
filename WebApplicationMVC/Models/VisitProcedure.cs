using System;
using System.Collections.Generic;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class VisitProcedure
{
    public int Id { get; set; }

    public int VisitId { get; set; }

    public string ProcedureType { get; set; } = null!;

    public string? Details { get; set; }
    public bool IsDeleted { get; set; } = true;
	public DateTime? TimePerformed { get; set; }

    public virtual PatientVisit Visit { get; set; } = null!;
}
