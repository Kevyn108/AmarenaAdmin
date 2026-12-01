using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeladeriaAdmin.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class VentasEfectivoTransferencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MontoEfectivo",
                table: "VentasDiarias",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoTransferencia",
                table: "VentasDiarias",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            // Ventas históricas: el Monto previo se asume como efectivo.
            migrationBuilder.Sql("""
                UPDATE dbo.VentasDiarias
                SET MontoEfectivo = Monto,
                    MontoTransferencia = 0
                WHERE MontoEfectivo = 0 AND MontoTransferencia = 0 AND Monto <> 0;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MontoEfectivo",
                table: "VentasDiarias");

            migrationBuilder.DropColumn(
                name: "MontoTransferencia",
                table: "VentasDiarias");
        }
    }
}
