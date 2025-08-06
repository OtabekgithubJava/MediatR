using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medium.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Foydalanuvchilar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Fish = table.Column<string>(type: "text", nullable: false),
                    Foydalanuvchi_nomi = table.Column<string>(type: "text", nullable: false),
                    Yaratilgan_vaqt = table.Column<string>(type: "text", nullable: false),
                    Tahrirlangan_vaqt = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foydalanuvchilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Maqolalar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Sarlavha = table.Column<string>(type: "text", nullable: false),
                    Matn = table.Column<string>(type: "text", nullable: false),
                    Yaratilgan_vaqt = table.Column<string>(type: "text", nullable: false),
                    Tahrirlangan_vaqt = table.Column<string>(type: "text", nullable: true),
                    Muallif_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maqolalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Maqolalar_Foydalanuvchilar_Muallif_id",
                        column: x => x.Muallif_id,
                        principalTable: "Foydalanuvchilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Maqolalar_Muallif_id",
                table: "Maqolalar",
                column: "Muallif_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Maqolalar");

            migrationBuilder.DropTable(
                name: "Foydalanuvchilar");
        }
    }
}
