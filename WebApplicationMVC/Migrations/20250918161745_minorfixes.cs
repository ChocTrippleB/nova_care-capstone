using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class minorfixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdministerMedications_Medication_MedicationId",
                table: "AdministerMedications");

            migrationBuilder.DropForeignKey(
                name: "FK_medicineSchedules_PatientInstruction_InstructionID",
                table: "medicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_medicineSchedules_Patients_PatientId",
                table: "medicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_medicineSchedules_PrescriptionItem_PrescriptionId",
                table: "medicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_medicineSchedules_Roles_RoleId",
                table: "medicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_medicineSchedules_Users_EmployeeID",
                table: "medicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_treatPatients_Patients_PatienId",
                table: "treatPatients");

            migrationBuilder.DropForeignKey(
                name: "FK_treatPatients_Roles_RoleId",
                table: "treatPatients");

            migrationBuilder.DropForeignKey(
                name: "FK_treatPatients_Users_EmployeeID",
                table: "treatPatients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_treatPatients",
                table: "treatPatients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_medicineSchedules",
                table: "medicineSchedules");

            migrationBuilder.RenameTable(
                name: "treatPatients",
                newName: "TreatPatients");

            migrationBuilder.RenameTable(
                name: "medicineSchedules",
                newName: "MedicineSchedules");

            migrationBuilder.RenameIndex(
                name: "IX_treatPatients_RoleId",
                table: "TreatPatients",
                newName: "IX_TreatPatients_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_treatPatients_PatienId",
                table: "TreatPatients",
                newName: "IX_TreatPatients_PatienId");

            migrationBuilder.RenameIndex(
                name: "IX_treatPatients_EmployeeID",
                table: "TreatPatients",
                newName: "IX_TreatPatients_EmployeeID");

            migrationBuilder.RenameIndex(
                name: "IX_medicineSchedules_RoleId",
                table: "MedicineSchedules",
                newName: "IX_MedicineSchedules_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_medicineSchedules_PrescriptionId",
                table: "MedicineSchedules",
                newName: "IX_MedicineSchedules_PrescriptionId");

            migrationBuilder.RenameIndex(
                name: "IX_medicineSchedules_PatientId",
                table: "MedicineSchedules",
                newName: "IX_MedicineSchedules_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_medicineSchedules_InstructionID",
                table: "MedicineSchedules",
                newName: "IX_MedicineSchedules_InstructionID");

            migrationBuilder.RenameIndex(
                name: "IX_medicineSchedules_EmployeeID",
                table: "MedicineSchedules",
                newName: "IX_MedicineSchedules_EmployeeID");

            migrationBuilder.RenameColumn(
                name: "MedicationId",
                table: "AdministerMedications",
                newName: "WardMedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AdministerMedications_MedicationId",
                table: "AdministerMedications",
                newName: "IX_AdministerMedications_WardMedicationId");

            migrationBuilder.AlterColumn<int>(
                name: "WardMedicationId",
                table: "PrescriptionItem",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "WardConsumableConsumableId",
                table: "PrescriptionItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WardConsumableId",
                table: "PrescriptionItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WardConsumableWardId",
                table: "PrescriptionItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TreatPatients",
                table: "TreatPatients",
                column: "TreatmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MedicineSchedules",
                table: "MedicineSchedules",
                column: "ScheduleID");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItem_WardConsumableWardId_WardConsumableConsumableId",
                table: "PrescriptionItem",
                columns: new[] { "WardConsumableWardId", "WardConsumableConsumableId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AdministerMedications_WardMedication_WardMedicationId",
                table: "AdministerMedications",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineSchedules_PatientInstruction_InstructionID",
                table: "MedicineSchedules",
                column: "InstructionID",
                principalTable: "PatientInstruction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineSchedules_Patients_PatientId",
                table: "MedicineSchedules",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineSchedules_PrescriptionItem_PrescriptionId",
                table: "MedicineSchedules",
                column: "PrescriptionId",
                principalTable: "PrescriptionItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineSchedules_Roles_RoleId",
                table: "MedicineSchedules",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineSchedules_Users_EmployeeID",
                table: "MedicineSchedules",
                column: "EmployeeID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionItem_WardConsumable_WardConsumableWardId_WardConsumableConsumableId",
                table: "PrescriptionItem",
                columns: new[] { "WardConsumableWardId", "WardConsumableConsumableId" },
                principalTable: "WardConsumable",
                principalColumns: new[] { "WardId", "ConsumableId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreatPatients_Patients_PatienId",
                table: "TreatPatients",
                column: "PatienId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreatPatients_Roles_RoleId",
                table: "TreatPatients",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreatPatients_Users_EmployeeID",
                table: "TreatPatients",
                column: "EmployeeID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdministerMedications_WardMedication_WardMedicationId",
                table: "AdministerMedications");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_PatientInstruction_InstructionID",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_Patients_PatientId",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_PrescriptionItem_PrescriptionId",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_Roles_RoleId",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_Users_EmployeeID",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItem_WardConsumable_WardConsumableWardId_WardConsumableConsumableId",
                table: "PrescriptionItem");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatPatients_Patients_PatienId",
                table: "TreatPatients");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatPatients_Roles_RoleId",
                table: "TreatPatients");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatPatients_Users_EmployeeID",
                table: "TreatPatients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TreatPatients",
                table: "TreatPatients");

            migrationBuilder.DropIndex(
                name: "IX_PrescriptionItem_WardConsumableWardId_WardConsumableConsumableId",
                table: "PrescriptionItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MedicineSchedules",
                table: "MedicineSchedules");

            migrationBuilder.DropColumn(
                name: "WardConsumableConsumableId",
                table: "PrescriptionItem");

            migrationBuilder.DropColumn(
                name: "WardConsumableId",
                table: "PrescriptionItem");

            migrationBuilder.DropColumn(
                name: "WardConsumableWardId",
                table: "PrescriptionItem");

            migrationBuilder.RenameTable(
                name: "TreatPatients",
                newName: "treatPatients");

            migrationBuilder.RenameTable(
                name: "MedicineSchedules",
                newName: "medicineSchedules");

            migrationBuilder.RenameIndex(
                name: "IX_TreatPatients_RoleId",
                table: "treatPatients",
                newName: "IX_treatPatients_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_TreatPatients_PatienId",
                table: "treatPatients",
                newName: "IX_treatPatients_PatienId");

            migrationBuilder.RenameIndex(
                name: "IX_TreatPatients_EmployeeID",
                table: "treatPatients",
                newName: "IX_treatPatients_EmployeeID");

            migrationBuilder.RenameIndex(
                name: "IX_MedicineSchedules_RoleId",
                table: "medicineSchedules",
                newName: "IX_medicineSchedules_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_MedicineSchedules_PrescriptionId",
                table: "medicineSchedules",
                newName: "IX_medicineSchedules_PrescriptionId");

            migrationBuilder.RenameIndex(
                name: "IX_MedicineSchedules_PatientId",
                table: "medicineSchedules",
                newName: "IX_medicineSchedules_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_MedicineSchedules_InstructionID",
                table: "medicineSchedules",
                newName: "IX_medicineSchedules_InstructionID");

            migrationBuilder.RenameIndex(
                name: "IX_MedicineSchedules_EmployeeID",
                table: "medicineSchedules",
                newName: "IX_medicineSchedules_EmployeeID");

            migrationBuilder.RenameColumn(
                name: "WardMedicationId",
                table: "AdministerMedications",
                newName: "MedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AdministerMedications_WardMedicationId",
                table: "AdministerMedications",
                newName: "IX_AdministerMedications_MedicationId");

            migrationBuilder.AlterColumn<int>(
                name: "WardMedicationId",
                table: "PrescriptionItem",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_treatPatients",
                table: "treatPatients",
                column: "TreatmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_medicineSchedules",
                table: "medicineSchedules",
                column: "ScheduleID");

            migrationBuilder.AddForeignKey(
                name: "FK_AdministerMedications_Medication_MedicationId",
                table: "AdministerMedications",
                column: "MedicationId",
                principalTable: "Medication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_medicineSchedules_PatientInstruction_InstructionID",
                table: "medicineSchedules",
                column: "InstructionID",
                principalTable: "PatientInstruction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_medicineSchedules_Patients_PatientId",
                table: "medicineSchedules",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_medicineSchedules_PrescriptionItem_PrescriptionId",
                table: "medicineSchedules",
                column: "PrescriptionId",
                principalTable: "PrescriptionItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_medicineSchedules_Roles_RoleId",
                table: "medicineSchedules",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_medicineSchedules_Users_EmployeeID",
                table: "medicineSchedules",
                column: "EmployeeID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_treatPatients_Patients_PatienId",
                table: "treatPatients",
                column: "PatienId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_treatPatients_Roles_RoleId",
                table: "treatPatients",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_treatPatients_Users_EmployeeID",
                table: "treatPatients",
                column: "EmployeeID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
