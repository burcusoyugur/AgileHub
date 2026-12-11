using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgileHub.Migrations
{
    /// <inheritdoc />
    public partial class GorevTamamlanmaTarihi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TamamlanmaTarihi",
                table: "Gorevler",
                type: "datetime2",
                nullable: true);

            // Mevcut Bitti görevlerin (GorevDurumu.Bitti = 3) ne zaman bittiği bilinmiyor; tahmini bir tarih verilir:
            // sprintteyse sprintin bitiş tarihi ile şimdiden erken olanı, sprintsizse oluşturma tarihi.
            migrationBuilder.Sql(@"
                UPDATE g
                SET g.TamamlanmaTarihi = CASE
                    WHEN s.Id IS NULL THEN g.OlusturmaTarihi
                    WHEN s.BitisTarihi < GETDATE() THEN s.BitisTarihi
                    ELSE GETDATE()
                END
                FROM Gorevler g
                LEFT JOIN Sprintler s ON s.Id = g.SprintId
                WHERE g.Durum = 3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TamamlanmaTarihi",
                table: "Gorevler");
        }
    }
}
