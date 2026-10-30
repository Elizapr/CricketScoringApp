using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CricketScoringApp.Migrations
{
    /// <inheritdoc />
    public partial class RenamedDismissalPlayerAndId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Players_DismissalPlayerId",
                table: "Deliveries");

            migrationBuilder.RenameColumn(
                name: "DismissalPlayerId",
                table: "Deliveries",
                newName: "DismissedPlayerId");

            migrationBuilder.RenameIndex(
                name: "IX_Deliveries_DismissalPlayerId",
                table: "Deliveries",
                newName: "IX_Deliveries_DismissedPlayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Players_DismissedPlayerId",
                table: "Deliveries",
                column: "DismissedPlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Players_DismissedPlayerId",
                table: "Deliveries");

            migrationBuilder.RenameColumn(
                name: "DismissedPlayerId",
                table: "Deliveries",
                newName: "DismissalPlayerId");

            migrationBuilder.RenameIndex(
                name: "IX_Deliveries_DismissedPlayerId",
                table: "Deliveries",
                newName: "IX_Deliveries_DismissalPlayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Players_DismissalPlayerId",
                table: "Deliveries",
                column: "DismissalPlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
