using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ont3010_Project_YA2024.Migrations
{
    /// <inheritdoc />
    public partial class Sozembhele : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fridges_Employees_EmployeeId",
                table: "Fridges");

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "Fridges",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Fridges_Employees_EmployeeId",
                table: "Fridges",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fridges_Employees_EmployeeId",
                table: "Fridges");

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "Fridges",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Fridges_Employees_EmployeeId",
                table: "Fridges",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
