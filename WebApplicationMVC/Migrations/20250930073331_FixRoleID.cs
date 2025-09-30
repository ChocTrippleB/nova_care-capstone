using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class FixRoleID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AskForAssistance_Roles_RolesId",
                table: "AskForAssistance");

            migrationBuilder.RenameColumn(
                name: "RolesId",
                table: "AskForAssistance",
                newName: "RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AskForAssistance_RolesId",
                table: "AskForAssistance",
                newName: "IX_AskForAssistance_RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AskForAssistance_Roles_RoleId",
                table: "AskForAssistance",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AskForAssistance_Roles_RoleId",
                table: "AskForAssistance");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "AskForAssistance",
                newName: "RolesId");

            migrationBuilder.RenameIndex(
                name: "IX_AskForAssistance_RoleId",
                table: "AskForAssistance",
                newName: "IX_AskForAssistance_RolesId");

            migrationBuilder.AddForeignKey(
                name: "FK_AskForAssistance_Roles_RolesId",
                table: "AskForAssistance",
                column: "RolesId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
