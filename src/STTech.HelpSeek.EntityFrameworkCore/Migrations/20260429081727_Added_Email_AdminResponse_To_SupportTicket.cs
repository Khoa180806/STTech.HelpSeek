using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STTech.HelpSeek.Migrations
{
    /// <inheritdoc />
    public partial class Added_Email_AdminResponse_To_SupportTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminResponse",
                table: "SupportTickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "SupportTickets",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminResponse",
                table: "SupportTickets");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "SupportTickets");
        }
    }
}
