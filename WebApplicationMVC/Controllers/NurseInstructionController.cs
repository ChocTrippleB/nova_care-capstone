using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Models.Kananelo
{
	public class NurseInstructionController : Controller
	{
		private readonly AppDbContext _context;

		public NurseInstructionController(AppDbContext context)
		{
			_context = context;
		}
		//
		public async Task<IActionResult> Index()
		{
			var patients = await _context.Patients
				.Include(p=> p.Ward)
				.ToListAsync();

			return View(patients);
		}
		//Search for a specific Patient by their first or last name
		public async Task<IActionResult> Search(string query)
		{
			if (string.IsNullOrEmpty(query))
			{
				return RedirectToAction("Index");
			}
			var patients = await _context.Patients
				.Where(p => p.FirstName.Contains(query) || p.LastName.Contains(query))
				.ToListAsync();
			return View("Index", patients);
		}

		public async Task<IActionResult> InstructionsView(int id)
		{
			var patient = await _context.Patients.FindAsync(id);
			var instructions = await _context.PatientInstruction
				.Include(i => i.Visit)
				.ThenInclude(v => v.Doctor)
				.Where(i => i.Visit.PatientId == id && i.IsDeleted)
				.ToListAsync();

			var vm = new NurseInstructionView
			{
				Patient = patient,
				Instructions = instructions
			};

			return View(vm);
		}

		[HttpPost]
		public async Task<IActionResult> MarkCompleted(int id)
		{
			var instruction = await _context.PatientInstruction
				.Include(i => i.Visit)
				.FirstOrDefaultAsync(i => i.Id == id);

			if (instruction == null) return NotFound();

			instruction.Status = "Completed";
			instruction.CompletedAt = DateTime.Now;
			await _context.SaveChangesAsync();

			return RedirectToAction("ViewInstructions","NurseInstruction", new { patientId = instruction.Visit.PatientId });
		}
		//This method prints the instructions for a specific patient
		public IActionResult DownloadPdf(int id)
		{
			var patient = _context.Patients.Find(id);
			var instructions = _context.PatientInstruction
				.Include(i => i.Visit)
				.ThenInclude(v => v.Doctor)
				.Where(i => i.Visit.PatientId == id && i.Status == "Completed")
				.ToList();

			using (var ms = new MemoryStream())
			{
				var doc = new Document();
				PdfWriter.GetInstance(doc, ms).CloseStream = false;
				doc.Open();

				// Header
				
				doc.Add(new Paragraph($"Instruction for : {patient.FirstName} {patient.LastName}"));
				doc.Add(new Paragraph($"Date of Birth: {patient.DateOfBirth.ToShortDateString()}"));
				doc.Add(new Paragraph($"Gender: {patient.Gender}"));
				doc.Add(new Paragraph($"Contact: {patient.ContactNumber}"));
				doc.Add(new Paragraph($"Ward: {patient.Ward?.Name}"));
				doc.Add(new Paragraph(" "));
				doc.Add(new Paragraph("Completed Instructions:"));
				doc.Add(new Paragraph(" "));

				// Table
				var table = new PdfPTable(4);
				table.AddCell("Visit Date");
				table.AddCell("Doctor");
				table.AddCell("Instruction");
				table.AddCell("Completed At");

				foreach (var i in instructions)
				{
					table.AddCell(i.Visit.VisitDate.ToShortDateString());
					table.AddCell(i.Visit.Doctor.FullName);
					table.AddCell(i.InstructionText);
					table.AddCell(i.CompletedAt?.ToString("dd MMM yyyy HH:mm"));
				}
				
				doc.Add(table);
				// Footer
				doc.Close();

				// Reset the memory stream position
				ms.Position = 0;
				// Return the PDF file
				return File(ms.ToArray(), "application/pdf", $"Instructions_{patient.FirstName}_{patient.LastName}.pdf");
			}
		}
	}
}
