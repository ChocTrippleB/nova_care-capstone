using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class FixRolesindbcon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdministerMedications_Roles_RoleId",
                table: "AdministerMedications");

            migrationBuilder.DropForeignKey(
                name: "FK_AskForAssistance_Roles_RoleId",
                table: "AskForAssistance");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicationTime_Roles_RoleId",
                table: "MedicationTime");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineSchedules_Roles_RoleId",
                table: "MedicineSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientVitals_Roles_RoleId",
                table: "PatientVitals");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatPatients_Roles_RoleId",
                table: "TreatPatients");

            migrationBuilder.DropIndex(
                name: "IX_TreatPatients_RoleId",
                table: "TreatPatients");

            migrationBuilder.DropIndex(
                name: "IX_PatientVitals_RoleId",
                table: "PatientVitals");

            migrationBuilder.DropIndex(
                name: "IX_MedicineSchedules_RoleId",
                table: "MedicineSchedules");

            migrationBuilder.DropIndex(
                name: "IX_MedicationTime_RoleId",
                table: "MedicationTime");

            migrationBuilder.DropIndex(
                name: "IX_AskForAssistance_RoleId",
                table: "AskForAssistance");

            migrationBuilder.DropIndex(
                name: "IX_AdministerMedications_RoleId",
                table: "AdministerMedications");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "TreatPatients");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "PatientVitals");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "MedicineSchedules");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "MedicationTime");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "AskForAssistance");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "AdministerMedications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "TreatPatients",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "PatientVitals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "MedicineSchedules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "MedicationTime",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "AskForAssistance",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "AdministerMedications",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TreatPatients_RoleId",
                table: "TreatPatients",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientVitals_RoleId",
                table: "PatientVitals",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineSchedules_RoleId",
                table: "MedicineSchedules",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationTime_RoleId",
                table: "MedicationTime",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AskForAssistance_RoleId",
                table: "AskForAssistance",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AdministerMedications_RoleId",
                table: "AdministerMedications",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdministerMedications_Roles_RoleId",
                table: "AdministerMedications",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AskForAssistance_Roles_RoleId",
                table: "AskForAssistance",
                column: "RoleId",
                principalTable: "Roles",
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
                name: "FK_MedicineSchedules_Roles_RoleId",
                table: "MedicineSchedules",
                column: "RoleId",
                principalTable: "Roles",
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
                name: "FK_TreatPatients_Roles_RoleId",
                table: "TreatPatients",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
