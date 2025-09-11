using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models.Kananelo
{
	public class AdministerMedication
	{
		[Key]
		public int AdMinisterID { get; set; }

		[Required]
		[ForeignKey("Patient")]
		public int PatientId { get; set; }

		[Required]
		[ForeignKey("ApplicationUser")]
		public Guid EmployeeID { get; set; }

		[Required]
		[ForeignKey("Medication")]
		public string MedicationId { get; set; }

		//Test Roles
		[Required]
		[ForeignKey("Role")]
		public Guid RoleId { get; set; }

		[Required]
		//Date issued
		public DateOnly Date { get; set; }


		public virtual Patient Patient { get; set; }
		public virtual ApplicationUser ApplicationUser { get; set; }
		public virtual Medication Medication { get; set; }

		//Test Role
		public virtual ApplicationRole Role { get; set; }
	}
}
