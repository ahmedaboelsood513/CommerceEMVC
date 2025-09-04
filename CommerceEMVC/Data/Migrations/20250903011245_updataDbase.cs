using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommerceEMVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class updataDbase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CartItems",
                table: "CartItems");

            migrationBuilder.RenameTable(
                name: "CartItems",
                newName: "CartItemsDB");

            migrationBuilder.RenameColumn(
                name: "AddedAt",
                table: "CartItemsDB",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "CartItemsDB",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CartItemsDB",
                table: "CartItemsDB",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CartItemsDB",
                table: "CartItemsDB");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CartItemsDB");

            migrationBuilder.RenameTable(
                name: "CartItemsDB",
                newName: "CartItems");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "CartItems",
                newName: "AddedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CartItems",
                table: "CartItems",
                column: "Id");
        }
    }
}
