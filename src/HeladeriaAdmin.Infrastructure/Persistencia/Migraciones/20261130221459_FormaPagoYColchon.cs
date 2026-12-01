using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeladeriaAdmin.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class FormaPagoYColchon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormaPago",
                table: "Gastos",
                type: "varchar(20)",
                nullable: false,
                defaultValue: "Efectivo");

            migrationBuilder.CreateTable(
                name: "MovimientosColchon",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    TipoMovimiento = table.Column<string>(type: "varchar(20)", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observacion = table.Column<string>(type: "varchar(250)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UsuarioCreacion = table.Column<string>(type: "varchar(50)", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "varchar(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosColchon", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gastos_FormaPago",
                table: "Gastos",
                column: "FormaPago");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosColchon_Fecha",
                table: "MovimientosColchon",
                column: "Fecha");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimientosColchon");

            migrationBuilder.DropIndex(
                name: "IX_Gastos_FormaPago",
                table: "Gastos");

            migrationBuilder.DropColumn(
                name: "FormaPago",
                table: "Gastos");
        }
    }
}
