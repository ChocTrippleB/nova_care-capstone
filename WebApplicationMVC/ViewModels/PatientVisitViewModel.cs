namespace WebApplicationMVC.ViewModels
{
	public class PatientVisitViewModel
	{
		public int PatientId { get; set; }
		public DateTime VisitDate { get; set; }
		public string? VisitType { get; set; }
		public string? Notes { get; set; }
		public bool? IsFollowUp { get; set; }

	}
}
