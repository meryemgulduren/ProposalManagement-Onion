using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SO.Persistence.Migrations
{
    public partial class AddWorkPlanFinancialFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystemRoot",
                table: "WorkPlanItems",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeHours",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerDiem",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponsibleKey",
                table: "WorkPlanItems",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true)
                .Annotation("MySQL:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ResponsibleName",
                table: "WorkPlanItems",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true)
                .Annotation("MySQL:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitRate",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeekendHours",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkingHours",
                table: "WorkPlanItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SystemKey",
                table: "WorkPlanItems",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true)
                .Annotation("MySQL:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystemRoot",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "OvertimeHours",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "PerDiem",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "ResponsibleKey",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "ResponsibleName",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "UnitRate",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "WeekendHours",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "WorkingHours",
                table: "WorkPlanItems");

            migrationBuilder.DropColumn(
                name: "SystemKey",
                table: "WorkPlanItems");
        }
    }
}

