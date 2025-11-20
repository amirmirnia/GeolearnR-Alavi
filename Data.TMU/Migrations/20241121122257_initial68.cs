using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.TMU.Migrations
{
    public partial class initial68 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFileDownload_filedownload_FileDownloadId",
                table: "UserFileDownload");

            migrationBuilder.DropIndex(
                name: "IX_UserFileDownload_FileDownloadId",
                table: "UserFileDownload");

            migrationBuilder.DropColumn(
                name: "FileDownloadId",
                table: "UserFileDownload");

            migrationBuilder.CreateIndex(
                name: "IX_UserFileDownload_FDId",
                table: "UserFileDownload",
                column: "FDId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFileDownload_filedownload_FDId",
                table: "UserFileDownload",
                column: "FDId",
                principalTable: "filedownload",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFileDownload_filedownload_FDId",
                table: "UserFileDownload");

            migrationBuilder.DropIndex(
                name: "IX_UserFileDownload_FDId",
                table: "UserFileDownload");

            migrationBuilder.AddColumn<int>(
                name: "FileDownloadId",
                table: "UserFileDownload",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserFileDownload_FileDownloadId",
                table: "UserFileDownload",
                column: "FileDownloadId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFileDownload_filedownload_FileDownloadId",
                table: "UserFileDownload",
                column: "FileDownloadId",
                principalTable: "filedownload",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
