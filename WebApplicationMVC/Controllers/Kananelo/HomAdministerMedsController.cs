using WebApplicationMVC.Data;
using WebApplicationMVC.Migrations;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationMVC.Controllers.Kananelo
{
    public class HomAdministerMedsController : Controller
    {
        private readonly AppDbContext app;
        private readonly UserManager<IdentityUser> userManager;

        public HomAdministerMedsController(AppDbContext app, UserManager<IdentityUser> userManager)
        {
            this.app = app;
            this.userManager = userManager;
        }

        public async Task< IActionResult> AdministerIndex(Guid? employeeId, int? patientId, string? medication)
        {
            //var data = await app.Administer.Include(e => e.Employee).Include(p => p.Patient).ToListAsync();
            var data = app.AdministerMedications.Include(e => e.ApplicationUser).Include(p => p.Patient).AsQueryable();
            if (employeeId.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeId);
            }
			if (patientId.HasValue)
			{
				data = data.Where(p=> p.PatientId == patientId);
			}
			if (medication!= null)
			{
				data = data.Where(m=> m.Medication.Name == medication);
			}
			ViewBag.patients = new SelectList(app.Patients, "PatientId", "LastName", patientId);
			ViewBag.employees = new SelectList(app.Users, "Id", "LastName", employeeId);
            //add mediaction table there
            ViewBag.medications = new SelectList(app.Medication, "Id", "Name", medication);
            return View(data.ToList());
        }


        // Add Medications given To patients
        public async Task<IActionResult> AdMinisterMeds()
        {
            var useremail = await userManager.GetUserAsync(User);
            if (useremail == null) { return NotFound("User Not found"); }

            var data = await app.Users.FirstOrDefaultAsync(e => e.Email == useremail.Email);
            if (data == null)
            {
                return NotFound();
            }
            //Suposedly get the role of a user using ID
            var Roles = await app.UserRoles.FindAsync(data);
            if (Roles == null)
            {
                return NotFound();
            }
            ViewBag.EmployeeID = data.Id;
            ViewBag.Employee = $"{Roles.RoleId} {data.LastName}";

            //returns the first and last name of the patient combined into 1 
            var listPatients = app.Patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.FirstName + " " + p.LastName
            }).ToList();
            ViewBag.Patient = listPatients;
            //         var medications = new List<AdministerMedication>
            //         {
            //	new AdministerMedication { MedName = "Paracetamol 500mg", strength = 1 },
            //          new AdministerMedication { MedName = "Aspirin 300mg", strength = 2 },
            //          new AdministerMedication { MedName = "Ibuprofen 400mg", strength = 3 },
            //          new AdministerMedication { MedName = "Cough Syrup (Dextromethorphan)", strength = 4 },
            //          new AdministerMedication { MedName = "Amoxicillin 500mg", strength = 5 },
            //          new AdministerMedication { MedName = "Azithromycin 250mg", strength = 6 },
            //          new AdministerMedication { MedName = "Metformin 500mg", strength = 7 },
            //          new AdministerMedication { MedName = "Amlodipine 5mg", strength = 8 },
            //          new AdministerMedication { MedName = "Enalapril 10mg", strength = 9 },
            //          new AdministerMedication { MedName = "Prednisone 10mg", strength = 10 },
            //          new AdministerMedication { MedName = "Warfarin 5mg", strength = 11 },
            //          new AdministerMedication { MedName = "Insulin Injection", strength = 12 },
            //          new AdministerMedication { MedName = "Diazepam 5mg", strength = 13 },
            //          new AdministerMedication { MedName = "Oxycodone 10mg", strength = 14 },
            //          new AdministerMedication { MedName = "Morphine 10mg", strength = 15 },
            //          new AdministerMedication { MedName = "Clozapine 100mg", strength = 16 },
            //          new AdministerMedication { MedName = "Methotrexate", strength = 17 },
            //          new AdministerMedication { MedName = "Cisplatin (Chemotherapy)", strength = 18 },
            //          new AdministerMedication { MedName = "Vancomycin IV", strength = 19 },
            //          new AdministerMedication { MedName = "Fentanyl Patch", strength = 20 }
            //};
            var medications = await app.Medication.ToListAsync();
            if (User.IsInRole("Nurse"))
            {
                medications = medications.Where(m => m.Strength <= 4).ToList();
            }
            else if ( User.IsInRole("Doctor") || User.IsInRole("Matron"))
            {
               
            }
            ViewBag.Medications = medications;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AdMinisterMeds(AdministerMedication administer)
        {
            try
            {
                app.AdministerMedications.Add(administer);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(AdministerIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }

        public async Task<IActionResult> EditAdministered (int? id)
        {
            if (id == null) { return NotFound("Patient And Medications not found"); }
            var useremail = await userManager.GetUserAsync(User);
            if (useremail == null) { return NotFound("User Not found"); }

            var data = await app.Users.FirstOrDefaultAsync(e => e.Email == useremail.Email);
            if (data == null)
            {
                return NotFound();
            }
			var Roles = await app.UserRoles.FindAsync(data);
			if (Roles == null)
			{
				return NotFound();
			}
			ViewBag.EmployeeID = data.Id;
            ViewBag.Employee = $"{Roles.RoleId} {data.LastName}";

            //returns the first and last name of the patient combined into 1 
            var listPatients = app.Patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.FirstName + " " + p.LastName
            }).ToList();
            ViewBag.Patient = listPatients;

			//var medications = new List<AdministerMedication>
			//{
			//	new AdministerMedication { MedName = "Paracetamol 500mg", strength = 1 },
			//	new AdministerMedication { MedName = "Aspirin 300mg", strength = 2 },
			//	new AdministerMedication { MedName = "Ibuprofen 400mg", strength = 3 },
			//	new AdministerMedication { MedName = "Cough Syrup (Dextromethorphan)", strength = 4 },
			//	new AdministerMedication { MedName = "Amoxicillin 500mg", strength = 5 },
			//	new AdministerMedication { MedName = "Azithromycin 250mg", strength = 6 },
			//	new AdministerMedication { MedName = "Metformin 500mg", strength = 7 },
			//	new AdministerMedication { MedName = "Amlodipine 5mg", strength = 8 },
			//	new AdministerMedication { MedName = "Enalapril 10mg", strength = 9 },
			//	new AdministerMedication { MedName = "Prednisone 10mg", strength = 10 },
			//	new AdministerMedication { MedName = "Warfarin 5mg", strength = 11 },
			//	new AdministerMedication { MedName = "Insulin Injection", strength = 12 },
			//	new AdministerMedication { MedName = "Diazepam 5mg", strength = 13 },
			//	new AdministerMedication { MedName = "Oxycodone 10mg", strength = 14 },
			//	new AdministerMedication { MedName = "Morphine 10mg", strength = 15 },
			//	new AdministerMedication { MedName = "Clozapine 100mg", strength = 16 },
			//	new AdministerMedication { MedName = "Methotrexate", strength = 17 },
			//	new AdministerMedication { MedName = "Cisplatin (Chemotherapy)", strength = 18 },
			//	new AdministerMedication { MedName = "Vancomycin IV", strength = 19 },
			//	new AdministerMedication { MedName = "Fentanyl Patch", strength = 20 }
			//};
			var medications = await app.Medication.ToListAsync();
			if (User.IsInRole("Nurse"))
			{
				medications = medications.Where(m => m.Strength <= 4).ToList();
			}
			else if (User.IsInRole("Doctor") || User.IsInRole("Matron"))
			{
				medications = medications.ToList();
			}
			ViewBag.Medications = medications;

			var user = await app.AdministerMedications.Include(e => e.ApplicationUser).Include(p => p.Patient).FirstOrDefaultAsync(a => a.AdMinisterID == id);
            if (user == null) { return NotFound(); } 
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> EditAdministered(int? id, AdministerMedication administer)
        {
            if(id== null) { return NotFound(); }
            try
            {
                app.Update(administer);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(AdministerIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
    }
}
