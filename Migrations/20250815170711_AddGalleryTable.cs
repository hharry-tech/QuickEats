using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quickeats.Migrations
{
    /// <inheritdoc />
    public partial class AddGalleryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Galleries_Restaurants_RestaurantId",
                table: "Galleries");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantGallery_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGallery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantGallery",
                table: "RestaurantGallery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Galleries",
                table: "Galleries");

            migrationBuilder.RenameTable(
                name: "RestaurantGallery",
                newName: "RestaurantGalleries");

            migrationBuilder.RenameTable(
                name: "Galleries",
                newName: "Gallery");

            migrationBuilder.RenameIndex(
                name: "IX_RestaurantGallery_RestaurantUserId",
                table: "RestaurantGalleries",
                newName: "IX_RestaurantGalleries_RestaurantUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Galleries_RestaurantId",
                table: "Gallery",
                newName: "IX_Gallery_RestaurantId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantGalleries",
                table: "RestaurantGalleries",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Gallery",
                table: "Gallery",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Gallery_Restaurants_RestaurantId",
                table: "Gallery",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantGalleries_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGalleries",
                column: "RestaurantUserId",
                principalTable: "RestaurantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gallery_Restaurants_RestaurantId",
                table: "Gallery");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantGalleries_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGalleries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantGalleries",
                table: "RestaurantGalleries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Gallery",
                table: "Gallery");

            migrationBuilder.RenameTable(
                name: "RestaurantGalleries",
                newName: "RestaurantGallery");

            migrationBuilder.RenameTable(
                name: "Gallery",
                newName: "Galleries");

            migrationBuilder.RenameIndex(
                name: "IX_RestaurantGalleries_RestaurantUserId",
                table: "RestaurantGallery",
                newName: "IX_RestaurantGallery_RestaurantUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Gallery_RestaurantId",
                table: "Galleries",
                newName: "IX_Galleries_RestaurantId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantGallery",
                table: "RestaurantGallery",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Galleries",
                table: "Galleries",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Galleries_Restaurants_RestaurantId",
                table: "Galleries",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantGallery_RestaurantUsers_RestaurantUserId",
                table: "RestaurantGallery",
                column: "RestaurantUserId",
                principalTable: "RestaurantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
