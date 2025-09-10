using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddressToPatient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Patient");

            migrationBuilder.AddColumn<int>(
                name: "PatientdID",
                table: "Addresses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_PatientdID",
                table: "Addresses",
                column: "PatientdID");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patient_PatientdID",
                table: "Addresses",
                column: "PatientdID",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Patient_PatientdID",
                table: "Addresses");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_PatientdID",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "PatientdID",
                table: "Addresses");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Patient",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
