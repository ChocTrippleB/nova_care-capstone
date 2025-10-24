using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace WebApplicationMVC.Controllers.Kananelo
{
    public class PatientVitalsController : Controller
    {
        private readonly AppDbContext app;
		private readonly RoleManager<ApplicationRole>roleManager;
        private readonly UserManager<ApplicationUser> userManager;

		public PatientVitalsController(AppDbContext app, UserManager<ApplicationUser> userManager,RoleManager<ApplicationRole> role)
		{
			this.app = app;
			this.roleManager = role;
			this.userManager = userManager;
		}


		//Return all the patients together with their vitals(change second employee to be patient Names)
		public async Task<IActionResult> IndexVitals(Guid? employeeid, int? patientid, int? painlevel, int? heartrate, int? temperature)
        {
            //var data = await app.vitals.Include(e => e.Employee).Include(p => p.Patient).ToListAsync();
            var data = app.PatientVitals.Include(e => e.ApplicationUser).Include(p => p.Patient).AsQueryable();
            if (employeeid.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeid);
            }
			if (patientid.HasValue)
			{
				data = data.Where(p=> p.PatientID == patientid);
			}
			if (painlevel.HasValue)
			{
				data = data.Where(l=> l.PainLevel== painlevel);
			}
			if (heartrate.HasValue)
			{
				data = data.Where(h=> h.HeartRate == heartrate);
			}
			if (temperature.HasValue)
			{
				data = data.Where(t=> t.Temperature == temperature);
			}
            var patients = await app.Patients.ToListAsync();
            if(patients== null) {return NotFound("The patients are not retrived");}
            var employee = await app.Users.ToListAsync();
            if (employee== null) {return NotFound("The users are not retrived");}
			ViewBag.patients = new SelectList(patients, "Id", "LastName", patientid);
			ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeid);

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();

            return View(await data.ToListAsync());
        }
        //record patient vitals
        public async Task<IActionResult> RecordPatientVitals()
        {
			
			// returns the comnabination of the role plus lastname of an employee so no confusion is made
			var user = await userManager.GetUserAsync(User);
			if (user == null)
			{
				return NotFound();
			}
			var role = await userManager.GetRolesAsync(user);
			if (role == null) { return NotFound(); }
			var roleName = role?.FirstOrDefault();
			var data = await app.Users.FirstOrDefaultAsync(e => e.Email == user.Email);
			if (data == null)
			{
				return NotFound();
			}

			ViewBag.EmployeeID = data?.Id;
			ViewBag.Employee = $"{roleName} {data?.LastName}";

			//returns the first and last name of the patient combined into 1 

			ViewBag.Patient = new SelectList(app.Patients
				.Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList()
				, "Id", "FullName");

            var createdAt = DateTime.Now;
            ViewBag.CreatedDate = createdAt.ToString("yyyy-MM-dd HH:mm");
			return View();
        }
        [HttpPost]
        public async Task<IActionResult> RecordPatientVitals(PatientVitals vitals)
        {
            try
            {
                app.Add(vitals);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(IndexVitals));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
        // Edit the patients vitals
        public async Task<IActionResult> EditPatientVitals(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var data = await app.PatientVitals.Include(e=> e.ApplicationUser).FirstOrDefaultAsync(d=> d.VitalsID == id);
            //Role getting
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            var roleName = role?.FirstOrDefault();
            // returns the comnabination of the role plus lastname of an employee so no confusion is made
            var listEmployees = app.MedicationTime.Select(e => new SelectListItem
            {
                // code converts the role and the employee into 1 select so confusion is not made making choosing easy
                // helped by chatgpt to apply it well
                Value = e.ApplicationUser.Id.ToString(),
                Text = roleName + " " + e.ApplicationUser.LastName // need to map Role
            }).ToList();
            ViewBag.Employee = listEmployees;

            //returns the first and last name of the patient combined into 1 
            var listPatients = app.Patients.Select(p => new SelectListItem
			{
				Value = p.Id.ToString(),
				Text = p.FirstName + " " + p.LastName
			}).ToList();
			ViewBag.Patient = listPatients;
			return View(data);
		}
        [HttpPost]
        public async Task<IActionResult> EditPatientVitals(int? id, PatientVitals vitals)
        {
            if(id==null)
            {
                return NotFound();
            }
            Console.WriteLine(vitals.EmployeeID);
            try
            {
                app.Update(vitals);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(IndexVitals));
            }
            catch(DbUpdateConcurrencyException)
            {
                throw;
            }
        }
		// test patient vitals chart
		public IActionResult Index(int patientId)
		{
			var patient = app.Patients.FirstOrDefault(p => p.Id == patientId);
			if (patient == null) return NotFound();

			ViewBag.PatientId = patientId;
			ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";
			return View();
		}

		[HttpGet]
		public IActionResult GetVitalsData(int patientId, string metric)
		{
			var vitals = app.PatientVitals
				.Where(v => v.PatientID == patientId)
				.OrderBy(v => v.VitalsID)
				.ToList();

			var data = vitals.Select((v, i) => new
			{
				Reading = $"Reading {i + 1}",
				Value = metric switch
				{
					"Temperature" => v.Temperature,
					"HeartRate" => v.HeartRate,
					"RaspiratoryRate" => v.RaspiratoryRate,
					"SystolicBp" => v.SystolicBp,
					"DiastolicBp" => v.DiastolicBp,
					"OxygenSaturation" => v.OxygenSaturation,
					"PainLevel" => v.PainLevel,
					"BloodGlueCose" => v.BloodGlueCose,
					_ => 0
				}
			});

			return Json(data);
		}
	}
}
