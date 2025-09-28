namespace WebApplicationMVC.ViewModels
{
	public class VisitScheduleViewModel
	{
		public int Id { get; set; }
		public int PatientId { get; set; }
		public DateTime ScheduledDate { get; set; }
		public string? Reason { get; set; }
		public bool? IsCompleted { get; set; }

	}
}
