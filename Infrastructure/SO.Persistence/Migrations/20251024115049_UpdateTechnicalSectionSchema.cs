using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SO.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTechnicalSectionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "TechnicalSections");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "TechnicalSections",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "TechnicalSections",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TechnicalSections",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "TechnicalSections",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "TechnicalSections",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "TechnicalSections",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TechnicalSections");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "TechnicalSections");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TechnicalSections");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TechnicalSections");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "TechnicalSections");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "TechnicalSections");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "TechnicalSections",
                type: "datetime(6)",
                nullable: true);
        }
    }
}
