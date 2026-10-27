using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CricketScoringApp.Migrations
{
    /// <inheritdoc />
    public partial class AddByeAndLegBye : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsBye",
                table: "Deliveries",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegBye",
                table: "Deliveries",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBye",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "IsLegBye",
                table: "Deliveries");
        }
    }
}
