using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SO.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkPlanItemCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkPlanItems_WorkPlanItems_ParentId",
                table: "WorkPlanItems");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSystemRoot",
                table: "WorkPlanItems",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkPlanItems_WorkPlanItems_ParentId",
                table: "WorkPlanItems",
                column: "ParentId",
                principalTable: "WorkPlanItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkPlanItems_WorkPlanItems_ParentId",
                table: "WorkPlanItems");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSystemRoot",
                table: "WorkPlanItems",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)",
                oldDefaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkPlanItems_WorkPlanItems_ParentId",
                table: "WorkPlanItems",
                column: "ParentId",
                principalTable: "WorkPlanItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
