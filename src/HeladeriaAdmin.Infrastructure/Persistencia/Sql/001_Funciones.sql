CREATE OR ALTER FUNCTION dbo.fn_TotalGastosPeriodo
(
    @Desde DATE,
    @Hasta DATE
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(Monto), 0)
    FROM dbo.Gastos
    WHERE Anulado = 0
      AND Fecha >= @Desde
      AND Fecha <= @Hasta;

    RETURN @Total;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_TotalGastosPeriodoPorForma
(
    @Desde DATE,
    @Hasta DATE,
    @FormaPago VARCHAR(20)
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(Monto), 0)
    FROM dbo.Gastos
    WHERE Anulado = 0
      AND Fecha >= @Desde
      AND Fecha <= @Hasta
      AND FormaPago = @FormaPago;

    RETURN @Total;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_TotalVentasPeriodo
(
    @Desde DATE,
    @Hasta DATE
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(Monto), 0)
    FROM dbo.VentasDiarias
    WHERE Fecha >= @Desde
      AND Fecha <= @Hasta;

    RETURN @Total;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_TotalVentasEfectivoPeriodo
(
    @Desde DATE,
    @Hasta DATE
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(MontoEfectivo), 0)
    FROM dbo.VentasDiarias
    WHERE Fecha >= @Desde
      AND Fecha <= @Hasta;

    RETURN @Total;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_TotalVentasTransferenciaPeriodo
(
    @Desde DATE,
    @Hasta DATE
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(MontoTransferencia), 0)
    FROM dbo.VentasDiarias
    WHERE Fecha >= @Desde
      AND Fecha <= @Hasta;

    RETURN @Total;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_SaldoColchon
()
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(
        CASE
            WHEN TipoMovimiento = 'Ingreso' THEN Monto
            WHEN TipoMovimiento = 'Retiro' THEN -Monto
            ELSE 0
        END), 0)
    FROM dbo.MovimientosColchon;

    RETURN @Total;
END;
GO
