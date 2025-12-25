using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bags_gifts_IdGift",
                table: "bags");

            migrationBuilder.DropForeignKey(
                name: "FK_bags_users_IdUser",
                table: "bags");

            migrationBuilder.DropColumn(
                name: "IdGift",
                table: "orders");

            migrationBuilder.RenameColumn(
                name: "IdUser",
                table: "orders",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "IdUser",
                table: "bags",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "IdGift",
                table: "bags",
                newName: "GiftId");

            migrationBuilder.RenameIndex(
                name: "IX_bags_IdUser",
                table: "bags",
                newName: "IX_bags_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_bags_IdGift",
                table: "bags",
                newName: "IX_bags_GiftId");

            migrationBuilder.CreateIndex(
                name: "IX_orders_UserId",
                table: "orders",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_bags_gifts_GiftId",
                table: "bags",
                column: "GiftId",
                principalTable: "gifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_bags_users_UserId",
                table: "bags",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_users_UserId",
                table: "orders",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bags_gifts_GiftId",
                table: "bags");

            migrationBuilder.DropForeignKey(
                name: "FK_bags_users_UserId",
                table: "bags");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_users_UserId",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_orders_UserId",
                table: "orders");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "orders",
                newName: "IdUser");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "bags",
                newName: "IdUser");

            migrationBuilder.RenameColumn(
                name: "GiftId",
                table: "bags",
                newName: "IdGift");

            migrationBuilder.RenameIndex(
                name: "IX_bags_UserId",
                table: "bags",
                newName: "IX_bags_IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_bags_GiftId",
                table: "bags",
                newName: "IX_bags_IdGift");

            migrationBuilder.AddColumn<int>(
                name: "IdGift",
                table: "orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_bags_gifts_IdGift",
                table: "bags",
                column: "IdGift",
                principalTable: "gifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_bags_users_IdUser",
                table: "bags",
                column: "IdUser",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
