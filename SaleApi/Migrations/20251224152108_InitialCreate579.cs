using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate579 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_gifts_domers_DonerId",
                table: "gifts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_domers",
                table: "domers");

            migrationBuilder.RenameTable(
                name: "domers",
                newName: "doners");

            migrationBuilder.AddPrimaryKey(
                name: "PK_doners",
                table: "doners",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_gifts_doners_DonerId",
                table: "gifts",
                column: "DonerId",
                principalTable: "doners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_gifts_doners_DonerId",
                table: "gifts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_doners",
                table: "doners");

            migrationBuilder.RenameTable(
                name: "doners",
                newName: "domers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_domers",
                table: "domers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_gifts_domers_DonerId",
                table: "gifts",
                column: "DonerId",
                principalTable: "domers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
