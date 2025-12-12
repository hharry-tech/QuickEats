using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quickeats.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantGallery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantGalleries_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGalleries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantGalleries",
                table: "RestaurantGalleries");

            migrationBuilder.RenameTable(
                name: "RestaurantGalleries",
                newName: "RestaurantGallery");

            migrationBuilder.RenameIndex(
                name: "IX_RestaurantGalleries_RestaurantUserId",
                table: "RestaurantGallery",
                newName: "IX_RestaurantGallery_RestaurantUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantGallery",
                table: "RestaurantGallery",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantGallery_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGallery",
                column: "RestaurantUserId",
                principalTable: "RestaurantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantGallery_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGallery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantGallery",
                table: "RestaurantGallery");

            migrationBuilder.RenameTable(
                name: "RestaurantGallery",
                newName: "RestaurantGalleries");

            migrationBuilder.RenameIndex(
                name: "IX_RestaurantGallery_RestaurantUserId",
                table: "RestaurantGalleries",
                newName: "IX_RestaurantGalleries_RestaurantUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantGalleries",
                table: "RestaurantGalleries",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantGalleries_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGalleries",
                column: "RestaurantUserId",
                principalTable: "RestaurantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
