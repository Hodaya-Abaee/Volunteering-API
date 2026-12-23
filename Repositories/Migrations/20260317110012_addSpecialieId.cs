using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class addSpecialieId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Specialize",
                table: "Tasks",
                newName: "SpecializeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_SpecializeId",
                table: "Tasks",
                column: "SpecializeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Specializations_SpecializeId",
                table: "Tasks",
                column: "SpecializeId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Specializations_SpecializeId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_SpecializeId",
                table: "Tasks");

            migrationBuilder.RenameColumn(
                name: "SpecializeId",
                table: "Tasks",
                newName: "Specialize");
        }
    }
}
