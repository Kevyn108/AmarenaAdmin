using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeladeriaAdmin.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ReservaSiguienteMesCierre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ReservaSiguienteMes",
                table: "CierresMes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReservaSiguienteMes",
                table: "CierresMes");
        }
    }
}
