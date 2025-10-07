namespace WebApplicationMVC.ViewModels
{
	public class VisitScheduleViewModel
	{
		public int Id { get; set; }
		public int PatientId { get; set; }
		public string ScheduleType { get; set; }
		public DateTime ScheduledDate { get; set; }
		public string? Reason { get; set; }
		public string Duration { get; set; }
		public string status { get; set; }
		public string? CancellationReason { get; set; }



	}
}
