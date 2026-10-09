using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SweetShowcase.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddSweetSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Sweets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Sweets");
        }
    }
}
