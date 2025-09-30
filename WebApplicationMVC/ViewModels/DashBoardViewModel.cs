namespace WebApplicationMVC.ViewModels
{
	public class DashBoardViewModel
	{
		public int TotalPatients { get; set; }
		public int TotalSchedules { get; set; }
		public int CompletedSchedules { get; set; }
		public int PendingSchedules { get; set; }
		public int Prescriptions { get; set; }
		public int DischargedPatients { get; set; }
	}
}
