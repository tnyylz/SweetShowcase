using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SweetShowcase.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddMobileHeroImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MobileBackgroundImageUrl",
                table: "HeroSections",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "HeroSections",
                keyColumn: "Id",
                keyValue: 1,
                column: "MobileBackgroundImageUrl",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobileBackgroundImageUrl",
                table: "HeroSections");
        }
    }
}
