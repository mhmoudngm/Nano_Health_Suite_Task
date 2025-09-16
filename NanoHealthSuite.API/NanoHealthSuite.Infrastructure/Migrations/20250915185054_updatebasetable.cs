using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NanoHealthSuite.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatebasetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ValidationLogs");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ValidationLogs");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Steps");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Steps");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ProcessStepExecutions");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ProcessStepExecutions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Processes");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Processes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Workflows",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Workflows",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ValidationLogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ValidationLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Steps",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Steps",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ProcessStepExecutions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ProcessStepExecutions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Processes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Processes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
