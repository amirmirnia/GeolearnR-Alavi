using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.TMU.Migrations
{
    public partial class initial60 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "courseCommentse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Parentid = table.Column<int>(type: "int", nullable: true),
                    idC = table.Column<int>(type: "int", nullable: false),
                    idU = table.Column<int>(type: "int", nullable: false),
                    comment = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAllow = table.Column<bool>(type: "bit", nullable: false),
                    IsVisit = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courseCommentse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_courseCommentse_Courses_idC",
                        column: x => x.idC,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_courseCommentse_Users_idU",
                        column: x => x.idU,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_courseCommentse_idC",
                table: "courseCommentse",
                column: "idC");

            migrationBuilder.CreateIndex(
                name: "IX_courseCommentse_idU",
                table: "courseCommentse",
                column: "idU");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "courseCommentse");
        }
    }
}
