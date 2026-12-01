DECLARE @CatId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM CategoriasGasto WHERE Activa = 1);
DECLARE @GastoId UNIQUEIDENTIFIER, @VentaId UNIQUEIDENTIFIER, @CierreId UNIQUEIDENTIFIER;
DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
DECLARE @Anio INT = YEAR(@Hoy);
DECLARE @Mes INT = MONTH(@Hoy);

EXEC dbo.usp_Gastos_Insertar
    @Fecha = @Hoy,
    @CategoriaGastoId = @CatId,
    @Descripcion = 'Smoke crema',
    @Monto = 20000,
    @FormaPago = 'Efectivo',
    @UsuarioCreacion = 'admin',
    @NuevoId = @GastoId OUTPUT;

EXEC dbo.usp_VentasDiarias_Insertar
    @Fecha = @Hoy,
    @MontoEfectivo = 250000,
    @MontoTransferencia = 150000,
    @Nota = 'Z smoke',
    @UsuarioCreacion = 'admin',
    @NuevoId = @VentaId OUTPUT;

DECLARE @Liq dbo.LiquidacionCierreTipo;
INSERT INTO @Liq (SocioId, Monto)
SELECT Id, CAST(ROUND(380000 * PorcentajeParticipacion / 100.0, 2) AS DECIMAL(18,2))
FROM Socios WHERE Activo = 1;

EXEC dbo.usp_CierresMes_Insertar
    @Anio = @Anio,
    @Mes = @Mes,
    @TotalVentas = 400000,
    @TotalGastos = 20000,
    @ResultadoNeto = 380000,
    @ReservaSiguienteMes = 0,
    @Estado = 'Cerrado',
    @UsuarioCreacion = 'admin',
    @Liquidaciones = @Liq,
    @NuevoId = @CierreId OUTPUT;

SELECT @GastoId AS GastoId, @VentaId AS VentaId, @CierreId AS CierreId;
SELECT COLUMN_NAME, DATA_TYPE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Gastos' AND COLUMN_NAME IN ('Id','Descripcion','UsuarioCreacion','FechaCreacion','UsuarioModificacion','FechaActualizacion')
ORDER BY COLUMN_NAME;
