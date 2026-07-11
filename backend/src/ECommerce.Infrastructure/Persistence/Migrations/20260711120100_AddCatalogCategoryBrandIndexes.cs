using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogCategoryBrandIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Categories_VendorId_Name",
                table: "Categories",
                columns: new[] { "VendorId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_VendorId_ParentCategoryId",
                table: "Categories",
                columns: new[] { "VendorId", "ParentCategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Brands_VendorId_Name",
                table: "Brands",
                columns: new[] { "VendorId", "Name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_VendorId_Name",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_VendorId_ParentCategoryId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Brands_VendorId_Name",
                table: "Brands");
        }
    }
}
