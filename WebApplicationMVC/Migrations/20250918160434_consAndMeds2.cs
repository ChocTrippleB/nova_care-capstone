using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class consAndMeds2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "WardConsumableId",
                table: "StockRequestItem",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId",
                table: "StockRequestItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId",
                table: "StockRequest",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_WardMedicationId",
                table: "StockRequestItem",
                column: "WardMedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_WardMedicationId",
                table: "StockRequest",
                column: "WardMedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockRequest_WardMedication_WardMedicationId",
                table: "StockRequest",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId",
                table: "StockRequestItem",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockRequest_WardMedication_WardMedicationId",
                table: "StockRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId",
                table: "StockRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_StockRequestItem_WardMedicationId",
                table: "StockRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_StockRequest_WardMedicationId",
                table: "StockRequest");

            migrationBuilder.DropColumn(
                name: "WardMedicationId",
                table: "StockRequestItem");

            migrationBuilder.DropColumn(
                name: "WardMedicationId",
                table: "StockRequest");

            migrationBuilder.AlterColumn<int>(
                name: "WardConsumableId",
                table: "StockRequestItem",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
