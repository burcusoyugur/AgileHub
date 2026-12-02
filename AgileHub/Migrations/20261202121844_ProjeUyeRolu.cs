using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgileHub.Migrations
{
    /// <inheritdoc />
    public partial class ProjeUyeRolu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Rol",
                table: "ProjeUyeleri",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Mevcut projelerde oluşturan kişi proje yöneticisi olur (ProjeRolu.Yonetici = 1).
            migrationBuilder.Sql(@"
                UPDATE pu
                SET pu.Rol = 1
                FROM ProjeUyeleri pu
                INNER JOIN Projeler p ON p.Id = pu.ProjeId
                WHERE pu.KullaniciId = p.OlusturanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rol",
                table: "ProjeUyeleri");
        }
    }
}
