using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.TMU.Migrations
{
    public partial class initial49 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DisCounts",
                columns: table => new
                {
                    IdDiscount = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TitelDiscount = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    PercentDiscount = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    StartDiscount = table.Column<DateTime>(type: "datetime2", maxLength: 100, nullable: false),
                    EndDiscount = table.Column<DateTime>(type: "datetime2", maxLength: 100, nullable: false),
                    CodeDiscount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatDisCountent = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisCounts", x => x.IdDiscount);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DisCounts");
        }
    }
}
