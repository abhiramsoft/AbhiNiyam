using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbhiRam.ERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EmployeePhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoContentType",
                schema: "HR",
                table: "Employees",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoPath",
                schema: "HR",
                table: "Employees",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PhotoVersion",
                schema: "HR",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoContentType",
                schema: "HR",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PhotoPath",
                schema: "HR",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PhotoVersion",
                schema: "HR",
                table: "Employees");
        }
    }
}
