using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SO.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTargetPriceToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Önce decimal değerleri string'e dönüştür
            migrationBuilder.Sql(@"
                UPDATE Proposals 
                SET TargetPrice = CAST(TargetPrice AS CHAR) 
                WHERE TargetPrice IS NOT NULL;
            ");

            // Sonra kolon tipini değiştir
            migrationBuilder.AlterColumn<string>(
                name: "TargetPrice",
                table: "Proposals",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TargetPrice",
                table: "Proposals",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true);
        }
    }
}
