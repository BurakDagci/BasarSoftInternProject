using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BasarSoftIntern.Migrations
{
    /// <inheritdoc />
    public partial class AddTypeColumnToPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "points",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "points");
        }
    }
}
