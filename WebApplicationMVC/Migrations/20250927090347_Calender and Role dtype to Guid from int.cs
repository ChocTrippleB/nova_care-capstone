using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class CalenderandRoledtypetoGuidfromint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AskForAssistance",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WardId = table.Column<int>(type: "int", nullable: false),
                    IsEmergency = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RolesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AskForAssistance", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_AskForAssistance_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AskForAssistance_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AskForAssistance_Users_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AskForAssistance_Ward_WardId",
                        column: x => x.WardId,
                        principalTable: "Ward",
                        principalColumn: "WardId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CalenderNotifications",
                columns: table => new
                {
                    CalenderNotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Roles = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalenderNotifications", x => x.CalenderNotificationId);
                    table.ForeignKey(
                        name: "FK_CalenderNotifications_Roles_Roles",
                        column: x => x.Roles,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalHistory",
                columns: table => new
                {
                    HistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    HasAllergies = table.Column<bool>(type: "bit", nullable: false),
                    AllergyDetails = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HasChronicIllness = table.Column<bool>(type: "bit", nullable: false),
                    ChronicIllnessDetails = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPregnant = table.Column<bool>(type: "bit", nullable: false),
                    UsesContraceptives = table.Column<bool>(type: "bit", nullable: false),
                    Smokes = table.Column<bool>(type: "bit", nullable: false),
                    DrinksAlcohol = table.Column<bool>(type: "bit", nullable: false),
                    FamilyHeartDisease = table.Column<bool>(type: "bit", nullable: false),
                    FamilyDiabetes = table.Column<bool>(type: "bit", nullable: false),
                    FamilyCancer = table.Column<bool>(type: "bit", nullable: false),
                    OtherNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalHistory", x => x.HistoryId);
                    table.ForeignKey(
                        name: "FK_MedicalHistory_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AskForAssistance_EmployeeID",
                table: "AskForAssistance",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_AskForAssistance_PatientId",
                table: "AskForAssistance",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_AskForAssistance_RolesId",
                table: "AskForAssistance",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "IX_AskForAssistance_WardId",
                table: "AskForAssistance",
                column: "WardId");

            migrationBuilder.CreateIndex(
                name: "IX_CalenderNotifications_Roles",
                table: "CalenderNotifications",
                column: "Roles");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistory_PatientId",
                table: "MedicalHistory",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AskForAssistance");

            migrationBuilder.DropTable(
                name: "CalenderNotifications");

            migrationBuilder.DropTable(
                name: "MedicalHistory");
        }
    }
}
