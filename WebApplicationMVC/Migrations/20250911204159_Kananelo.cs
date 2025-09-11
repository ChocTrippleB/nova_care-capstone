using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class Kananelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Patient_PatientdID",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Admission_Patient_PatientId",
                table: "Admission");

            migrationBuilder.DropForeignKey(
                name: "FK_Bed_Patient_PatientId",
                table: "Bed");

            migrationBuilder.DropForeignKey(
                name: "FK_DischargeInstruction_Patient_PatientId",
                table: "DischargeInstruction");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicationTime_Patient_PatientID",
                table: "MedicationTime");

            migrationBuilder.DropForeignKey(
                name: "FK_Patient_Ward_WardId",
                table: "Patient");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientMovement_Patient_PatientId",
                table: "PatientMovement");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVisit_Patient_PatientId",
                table: "PatientVisit");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVitals_Patient_PatientID",
                table: "PatientVitals");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescription_Patient_PatientId",
                table: "Prescription");

            migrationBuilder.DropForeignKey(
                name: "FK_VisitSchedule_Patient_PatientId",
                table: "VisitSchedule");

            migrationBuilder.DropTable(
                name: "TreatPatient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Patient",
                table: "Patient");

            migrationBuilder.RenameTable(
                name: "Patient",
                newName: "Patients");

            migrationBuilder.RenameIndex(
                name: "IX_Patient_WardId",
                table: "Patients",
                newName: "IX_Patients_WardId");

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "PatientVitals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "MedicationTime",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<int>(
                name: "Strength",
                table: "Medication",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WardId",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patients",
                table: "Patients",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AdministerMedications",
                columns: table => new
                {
                    AdMinisterID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicationId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministerMedications", x => x.AdMinisterID);
                    table.ForeignKey(
                        name: "FK_AdministerMedications_Medication_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdministerMedications_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdministerMedications_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdministerMedications_Users_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "medicineSchedules",
                columns: table => new
                {
                    ScheduleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    PrescriptionId = table.Column<int>(type: "int", nullable: false),
                    InstructionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicineSchedules", x => x.ScheduleID);
                    table.ForeignKey(
                        name: "FK_medicineSchedules_PatientInstruction_InstructionID",
                        column: x => x.InstructionID,
                        principalTable: "PatientInstruction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medicineSchedules_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medicineSchedules_PrescriptionItem_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "PrescriptionItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medicineSchedules_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medicineSchedules_Users_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "treatPatients",
                columns: table => new
                {
                    TreatmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatienId = table.Column<int>(type: "int", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TreatmentDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatPatients", x => x.TreatmentId);
                    table.ForeignKey(
                        name: "FK_treatPatients_Patients_PatienId",
                        column: x => x.PatienId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatPatients_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatPatients_Users_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientVitals_RoleId",
                table: "PatientVitals",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationTime_RoleId",
                table: "MedicationTime",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AdministerMedications_EmployeeID",
                table: "AdministerMedications",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_AdministerMedications_MedicationId",
                table: "AdministerMedications",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_AdministerMedications_PatientId",
                table: "AdministerMedications",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_AdministerMedications_RoleId",
                table: "AdministerMedications",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_medicineSchedules_EmployeeID",
                table: "medicineSchedules",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_medicineSchedules_InstructionID",
                table: "medicineSchedules",
                column: "InstructionID");

            migrationBuilder.CreateIndex(
                name: "IX_medicineSchedules_PatientId",
                table: "medicineSchedules",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_medicineSchedules_PrescriptionId",
                table: "medicineSchedules",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_medicineSchedules_RoleId",
                table: "medicineSchedules",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_treatPatients_EmployeeID",
                table: "treatPatients",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_treatPatients_PatienId",
                table: "treatPatients",
                column: "PatienId");

            migrationBuilder.CreateIndex(
                name: "IX_treatPatients_RoleId",
                table: "treatPatients",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patients_PatientdID",
                table: "Addresses",
                column: "PatientdID",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Admission_Patients_PatientId",
                table: "Admission",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bed_Patients_PatientId",
                table: "Bed",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DischargeInstruction_Patients_PatientId",
                table: "DischargeInstruction",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicationTime_Patients_PatientID",
                table: "MedicationTime",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicationTime_Roles_RoleId",
                table: "MedicationTime",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientMovement_Patients_PatientId",
                table: "PatientMovement",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Ward_WardId",
                table: "Patients",
                column: "WardId",
                principalTable: "Ward",
                principalColumn: "WardId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientVisit_Patients_PatientId",
                table: "PatientVisit",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientVitals_Patients_PatientID",
                table: "PatientVitals",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientVitals_Roles_RoleId",
                table: "PatientVitals",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Prescription_Patients_PatientId",
                table: "Prescription",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VisitSchedule_Patients_PatientId",
                table: "VisitSchedule",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Patients_PatientdID",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Admission_Patients_PatientId",
                table: "Admission");

            migrationBuilder.DropForeignKey(
                name: "FK_Bed_Patients_PatientId",
                table: "Bed");

            migrationBuilder.DropForeignKey(
                name: "FK_DischargeInstruction_Patients_PatientId",
                table: "DischargeInstruction");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicationTime_Patients_PatientID",
                table: "MedicationTime");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicationTime_Roles_RoleId",
                table: "MedicationTime");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientMovement_Patients_PatientId",
                table: "PatientMovement");

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Ward_WardId",
                table: "Patients");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVisit_Patients_PatientId",
                table: "PatientVisit");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVitals_Patients_PatientID",
                table: "PatientVitals");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVitals_Roles_RoleId",
                table: "PatientVitals");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescription_Patients_PatientId",
                table: "Prescription");

            migrationBuilder.DropForeignKey(
                name: "FK_VisitSchedule_Patients_PatientId",
                table: "VisitSchedule");

            migrationBuilder.DropTable(
                name: "AdministerMedications");

            migrationBuilder.DropTable(
                name: "medicineSchedules");

            migrationBuilder.DropTable(
                name: "treatPatients");

            migrationBuilder.DropIndex(
                name: "IX_PatientVitals_RoleId",
                table: "PatientVitals");

            migrationBuilder.DropIndex(
                name: "IX_MedicationTime_RoleId",
                table: "MedicationTime");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Patients",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "PatientVitals");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "MedicationTime");

            migrationBuilder.RenameTable(
                name: "Patients",
                newName: "Patient");

            migrationBuilder.RenameIndex(
                name: "IX_Patients_WardId",
                table: "Patient",
                newName: "IX_Patient_WardId");

            migrationBuilder.AlterColumn<string>(
                name: "Strength",
                table: "Medication",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WardId",
                table: "Patient",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patient",
                table: "Patient",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TreatPatient",
                columns: table => new
                {
                    TraementId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NurseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patienId = table.Column<int>(type: "int", nullable: false),
                    TreatmentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TreatmentType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatPatient", x => x.TraementId);
                    table.ForeignKey(
                        name: "FK_TreatPatient_Patient_patienId",
                        column: x => x.patienId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreatPatient_Users_NurseId",
                        column: x => x.NurseId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TreatPatient_NurseId",
                table: "TreatPatient",
                column: "NurseId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatPatient_patienId",
                table: "TreatPatient",
                column: "patienId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patient_PatientdID",
                table: "Addresses",
                column: "PatientdID",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Admission_Patient_PatientId",
                table: "Admission",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bed_Patient_PatientId",
                table: "Bed",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DischargeInstruction_Patient_PatientId",
                table: "DischargeInstruction",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicationTime_Patient_PatientID",
                table: "MedicationTime",
                column: "PatientID",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Patient_Ward_WardId",
                table: "Patient",
                column: "WardId",
                principalTable: "Ward",
                principalColumn: "WardId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientMovement_Patient_PatientId",
                table: "PatientMovement",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientVisit_Patient_PatientId",
                table: "PatientVisit",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientVitals_Patient_PatientID",
                table: "PatientVitals",
                column: "PatientID",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Prescription_Patient_PatientId",
                table: "Prescription",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VisitSchedule_Patient_PatientId",
                table: "VisitSchedule",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
