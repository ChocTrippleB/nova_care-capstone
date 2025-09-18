using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class consAndMeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItem_Medication_MedicationId",
                table: "PrescriptionItem");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "StockItem",
                newName: "QuantityCounted");

            migrationBuilder.RenameColumn(
                name: "MedicationId",
                table: "PrescriptionItem",
                newName: "WardMedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_PrescriptionItem_MedicationId",
                table: "PrescriptionItem",
                newName: "IX_PrescriptionItem_WardMedicationId");

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId",
                table: "StockItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WardMedication",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WardId = table.Column<int>(type: "int", nullable: false),
                    MedicationId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WardMedication", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WardMedication_Medication_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WardMedication_Ward_WardId",
                        column: x => x.WardId,
                        principalTable: "Ward",
                        principalColumn: "WardId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockAlert",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WardMedicationId = table.Column<int>(type: "int", nullable: true),
                    WardConsumableId = table.Column<int>(type: "int", nullable: true),
                    WardConsumableWardId = table.Column<int>(type: "int", nullable: true),
                    WardConsumableConsumableId = table.Column<int>(type: "int", nullable: true),
                    CurrentQuantity = table.Column<int>(type: "int", nullable: false),
                    ReorderLevel = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockAlert", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockAlert_WardConsumable_WardConsumableWardId_WardConsumableConsumableId",
                        columns: x => new { x.WardConsumableWardId, x.WardConsumableConsumableId },
                        principalTable: "WardConsumable",
                        principalColumns: new[] { "WardId", "ConsumableId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockAlert_WardMedication_WardMedicationId",
                        column: x => x.WardMedicationId,
                        principalTable: "WardMedication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockItem_WardMedicationId",
                table: "StockItem",
                column: "WardMedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAlert_WardConsumableWardId_WardConsumableConsumableId",
                table: "StockAlert",
                columns: new[] { "WardConsumableWardId", "WardConsumableConsumableId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockAlert_WardMedicationId",
                table: "StockAlert",
                column: "WardMedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_WardMedication_MedicationId",
                table: "WardMedication",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_WardMedication_WardId",
                table: "WardMedication",
                column: "WardId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionItem_WardMedication_WardMedicationId",
                table: "PrescriptionItem",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockItem_WardMedication_WardMedicationId",
                table: "StockItem",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItem_WardMedication_WardMedicationId",
                table: "PrescriptionItem");

            migrationBuilder.DropForeignKey(
                name: "FK_StockItem_WardMedication_WardMedicationId",
                table: "StockItem");

            migrationBuilder.DropTable(
                name: "StockAlert");

            migrationBuilder.DropTable(
                name: "WardMedication");

            migrationBuilder.DropIndex(
                name: "IX_StockItem_WardMedicationId",
                table: "StockItem");

            migrationBuilder.DropColumn(
                name: "WardMedicationId",
                table: "StockItem");

            migrationBuilder.RenameColumn(
                name: "QuantityCounted",
                table: "StockItem",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "WardMedicationId",
                table: "PrescriptionItem",
                newName: "MedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_PrescriptionItem_WardMedicationId",
                table: "PrescriptionItem",
                newName: "IX_PrescriptionItem_MedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionItem_Medication_MedicationId",
                table: "PrescriptionItem",
                column: "MedicationId",
                principalTable: "Medication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
