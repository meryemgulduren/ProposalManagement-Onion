using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SO.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeProposalAddressOnDeleteSetNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Addresses_AddressId",
                table: "Proposals");

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Addresses_AddressId",
                table: "Proposals",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Addresses_AddressId",
                table: "Proposals");

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Addresses_AddressId",
                table: "Proposals",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id");
        }
    }
}
