using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
	public class VisitProcedureViewModel
	{
		public int VisitId { get; set; }
		public string PatientName { get; set; }
		public DateTime VisitDate { get; set; }
		public List<VisitProcedure> Procedures { get; set; } = new();

	}
}
