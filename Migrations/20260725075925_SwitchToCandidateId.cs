using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BidProposalSystem.Migrations
{
    /// <inheritdoc />
    public partial class SwitchToCandidateId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // NOTE: This migration originally included DropColumn
            // (InternName), AddColumn (CandidateId), and CreateIndex
            // operations. All three were removed because the actual
            // database already had these changes applied manually
            // via SSMS during earlier troubleshooting. Only the
            // foreign key constraint (which was explicitly dropped
            // earlier while fixing a blocked table drop) still
            // needed to be re-created — so that's the only
            // operation left here.

            migrationBuilder.AddForeignKey(
                name: "FK_Bids_Users_CandidateId",
                table: "Bids",
                column: "CandidateId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bids_Users_CandidateId",
                table: "Bids");
        }
    }
}