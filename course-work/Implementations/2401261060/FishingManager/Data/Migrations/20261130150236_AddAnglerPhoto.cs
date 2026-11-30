using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FishingManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAnglerPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoPath",
                table: "Anglers",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoPath",
                table: "Anglers");
        }
    }
}
