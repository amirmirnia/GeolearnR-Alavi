using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.TMU.Migrations
{
    public partial class initial45 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "responseCode",
                table: "Wallet",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "retrievalReferenceNumber",
                table: "Wallet",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "systemTraceAuditNumber",
                table: "Wallet",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "terminalId",
                table: "Wallet",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tokenIdentity",
                table: "Wallet",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "responseCode",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "retrievalReferenceNumber",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "systemTraceAuditNumber",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "terminalId",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "tokenIdentity",
                table: "Wallet");
        }
    }
}
