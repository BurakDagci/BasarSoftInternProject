using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BasarSoftIntern.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePathToPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "points",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "points");
        }
    }
}
