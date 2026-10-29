using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CricketScoringApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDismissalToDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DismissalPlayerId",
                table: "Deliveries",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DismissalType",
                table: "Deliveries",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_DismissalPlayerId",
                table: "Deliveries",
                column: "DismissalPlayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Players_DismissalPlayerId",
                table: "Deliveries",
                column: "DismissalPlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Players_DismissalPlayerId",
                table: "Deliveries");

            migrationBuilder.DropIndex(
                name: "IX_Deliveries_DismissalPlayerId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "DismissalPlayerId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "DismissalType",
                table: "Deliveries");
        }
    }
}
