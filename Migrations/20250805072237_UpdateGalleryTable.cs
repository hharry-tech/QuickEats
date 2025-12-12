using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quickeats.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGalleryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GalleryId",
                table: "Galleries",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Galleries",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Galleries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Galleries_RestaurantId",
                table: "Galleries",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Galleries_Restaurants_RestaurantId",
                table: "Galleries",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Galleries_Restaurants_RestaurantId",
                table: "Galleries");

            migrationBuilder.DropIndex(
                name: "IX_Galleries_RestaurantId",
                table: "Galleries");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Galleries");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Galleries",
                newName: "GalleryId");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Galleries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
