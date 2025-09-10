using System;
using System.Collections.Generic;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class DischargeInstruction
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public Guid DoctorId { get; set; }

    public DateTime? DischargeDate { get; set; }

    public string? DiagnosisSummary { get; set; }

    public string? Instructions { get; set; }

    public DateTime? FollowUpDate { get; set; }

    public virtual ApplicationUser Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
