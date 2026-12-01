-- ========== Categorías ==========
CREATE OR ALTER PROCEDURE dbo.usp_CategoriasGasto_Listar
    @SoloActivas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Nombre, Activa, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.CategoriasGasto
        WHERE (@SoloActivas = 0 OR Activa = 1)
        ORDER BY Nombre;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CategoriasGasto_Insertar
    @Nombre VARCHAR(100),
    @Activa BIT = 1,
    @UsuarioCreacion VARCHAR(50),
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);

        INSERT INTO dbo.CategoriasGasto (Nombre, Activa, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Nombre, @Activa, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CategoriasGasto_Actualizar
    @Id UNIQUEIDENTIFIER,
    @Nombre VARCHAR(100),
    @Activa BIT,
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.CategoriasGasto
        SET Nombre = @Nombre,
            Activa = @Activa,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Gastos ==========
CREATE OR ALTER PROCEDURE dbo.usp_Gastos_Listar
    @Desde DATE = NULL,
    @Hasta DATE = NULL,
    @IncluirAnulados BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT
            g.Id,
            g.Fecha,
            g.CategoriaGastoId,
            c.Nombre AS CategoriaNombre,
            g.Descripcion,
            g.Monto,
            g.FormaPago,
            g.Anulado,
            g.FechaCreacion,
            g.UsuarioCreacion,
            g.FechaActualizacion,
            g.UsuarioModificacion
        FROM dbo.Gastos g
        INNER JOIN dbo.CategoriasGasto c ON c.Id = g.CategoriaGastoId
        WHERE (@Desde IS NULL OR g.Fecha >= @Desde)
          AND (@Hasta IS NULL OR g.Fecha <= @Hasta)
          AND (@IncluirAnulados = 1 OR g.Anulado = 0)
        ORDER BY g.Fecha DESC, g.Id DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Gastos_Obtener
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT
            g.Id,
            g.Fecha,
            g.CategoriaGastoId,
            c.Nombre AS CategoriaNombre,
            g.Descripcion,
            g.Monto,
            g.FormaPago,
            g.Anulado,
            g.FechaCreacion,
            g.UsuarioCreacion,
            g.FechaActualizacion,
            g.UsuarioModificacion
        FROM dbo.Gastos g
        INNER JOIN dbo.CategoriasGasto c ON c.Id = g.CategoriaGastoId
        WHERE g.Id = @Id;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Gastos_Insertar
    @Fecha DATE,
    @CategoriaGastoId UNIQUEIDENTIFIER,
    @Descripcion VARCHAR(250),
    @Monto DECIMAL(18,2),
    @FormaPago VARCHAR(20),
    @UsuarioCreacion VARCHAR(50),
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);

        INSERT INTO dbo.Gastos (Fecha, CategoriaGastoId, Descripcion, Monto, FormaPago, Anulado, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Fecha, @CategoriaGastoId, @Descripcion, @Monto, @FormaPago, 0, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Gastos_Actualizar
    @Id UNIQUEIDENTIFIER,
    @Fecha DATE,
    @CategoriaGastoId UNIQUEIDENTIFIER,
    @Descripcion VARCHAR(250),
    @Monto DECIMAL(18,2),
    @FormaPago VARCHAR(20),
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Gastos
        SET Fecha = @Fecha,
            CategoriaGastoId = @CategoriaGastoId,
            Descripcion = @Descripcion,
            Monto = @Monto,
            FormaPago = @FormaPago,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Gastos_Anular
    @Id UNIQUEIDENTIFIER,
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Gastos
        SET Anulado = 1,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Ventas ==========
CREATE OR ALTER PROCEDURE dbo.usp_VentasDiarias_Listar
    @Desde DATE = NULL,
    @Hasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Fecha, MontoEfectivo, MontoTransferencia, Monto, Nota,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.VentasDiarias
        WHERE (@Desde IS NULL OR Fecha >= @Desde)
          AND (@Hasta IS NULL OR Fecha <= @Hasta)
        ORDER BY Fecha DESC, Id DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_VentasDiarias_Obtener
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Fecha, MontoEfectivo, MontoTransferencia, Monto, Nota,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.VentasDiarias
        WHERE Id = @Id;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_VentasDiarias_ObtenerPorFecha
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Fecha, MontoEfectivo, MontoTransferencia, Monto, Nota,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.VentasDiarias
        WHERE Fecha = @Fecha;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_VentasDiarias_Insertar
    @Fecha DATE,
    @MontoEfectivo DECIMAL(18,2),
    @MontoTransferencia DECIMAL(18,2),
    @Nota VARCHAR(250) = NULL,
    @UsuarioCreacion VARCHAR(50),
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);
        DECLARE @Monto DECIMAL(18,2) = @MontoEfectivo + @MontoTransferencia;

        INSERT INTO dbo.VentasDiarias (Fecha, MontoEfectivo, MontoTransferencia, Monto, Nota, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Fecha, @MontoEfectivo, @MontoTransferencia, @Monto, @Nota, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_VentasDiarias_Actualizar
    @Id UNIQUEIDENTIFIER,
    @Fecha DATE,
    @MontoEfectivo DECIMAL(18,2),
    @MontoTransferencia DECIMAL(18,2),
    @Nota VARCHAR(250) = NULL,
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Monto DECIMAL(18,2) = @MontoEfectivo + @MontoTransferencia;

        UPDATE dbo.VentasDiarias
        SET Fecha = @Fecha,
            MontoEfectivo = @MontoEfectivo,
            MontoTransferencia = @MontoTransferencia,
            Monto = @Monto,
            Nota = @Nota,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Socios ==========
CREATE OR ALTER PROCEDURE dbo.usp_Socios_Listar
    @SoloActivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Nombre, PorcentajeParticipacion, Activo, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.Socios
        WHERE (@SoloActivos = 0 OR Activo = 1)
        ORDER BY Nombre;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Socios_Insertar
    @Nombre VARCHAR(100),
    @PorcentajeParticipacion DECIMAL(5,2),
    @Activo BIT = 1,
    @UsuarioCreacion VARCHAR(50),
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);

        INSERT INTO dbo.Socios (Nombre, PorcentajeParticipacion, Activo, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Nombre, @PorcentajeParticipacion, @Activo, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Socios_Actualizar
    @Id UNIQUEIDENTIFIER,
    @Nombre VARCHAR(100),
    @PorcentajeParticipacion DECIMAL(5,2),
    @Activo BIT,
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Socios
        SET Nombre = @Nombre,
            PorcentajeParticipacion = @PorcentajeParticipacion,
            Activo = @Activo,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Colchón ==========
CREATE OR ALTER PROCEDURE dbo.usp_Colchon_ObtenerResumen
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT
            dbo.fn_SaldoColchon() AS Saldo,
            ISNULL((SELECT SUM(Monto) FROM dbo.MovimientosColchon WHERE TipoMovimiento = 'Ingreso'), 0) AS TotalIngresos,
            ISNULL((SELECT SUM(Monto) FROM dbo.MovimientosColchon WHERE TipoMovimiento = 'Retiro'), 0) AS TotalRetiros;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Colchon_Listar
    @Desde DATE = NULL,
    @Hasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT
            Id,
            Fecha,
            TipoMovimiento,
            Monto,
            Observacion,
            FechaCreacion,
            UsuarioCreacion,
            FechaActualizacion,
            UsuarioModificacion
        FROM dbo.MovimientosColchon
        WHERE (@Desde IS NULL OR Fecha >= @Desde)
          AND (@Hasta IS NULL OR Fecha <= @Hasta)
        ORDER BY Fecha DESC, FechaCreacion DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Colchon_Registrar
    @Fecha DATE,
    @TipoMovimiento VARCHAR(20),
    @Monto DECIMAL(18,2),
    @Observacion VARCHAR(250),
    @UsuarioCreacion VARCHAR(50),
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @TipoMovimiento = 'Retiro' AND @Monto > dbo.fn_SaldoColchon()
        BEGIN
            THROW 50001, 'El retiro supera el saldo disponible del colchón.', 1;
        END

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);

        INSERT INTO dbo.MovimientosColchon (Fecha, TipoMovimiento, Monto, Observacion, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Fecha, @TipoMovimiento, @Monto, @Observacion, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Dashboard / totales ==========
CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_Totales
    @FechaReferencia DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferencia), MONTH(@FechaReferencia), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferencia);
        DECLARE @HastaSerie DATE = CASE WHEN @FechaReferencia < @FinMes THEN @FechaReferencia ELSE @FinMes END;
        DECLARE @VentasDia DECIMAL(18,2) = dbo.fn_TotalVentasPeriodo(@FechaReferencia, @FechaReferencia);
        DECLARE @GastosDia DECIMAL(18,2) = dbo.fn_TotalGastosPeriodo(@FechaReferencia, @FechaReferencia);
        DECLARE @VentasMes DECIMAL(18,2) = dbo.fn_TotalVentasPeriodo(@InicioMes, @FinMes);
        DECLARE @GastosMes DECIMAL(18,2) = dbo.fn_TotalGastosPeriodo(@InicioMes, @FinMes);
        DECLARE @UtilidadMes DECIMAL(18,2) = @VentasMes - @GastosMes;
        DECLARE @DiasConVenta INT =
        (
            SELECT COUNT(*)
            FROM dbo.VentasDiarias
            WHERE Fecha >= @InicioMes AND Fecha <= @FinMes
        );
        DECLARE @DiasConGasto INT =
        (
            SELECT COUNT(DISTINCT Fecha)
            FROM dbo.Gastos
            WHERE Anulado = 0
              AND Fecha >= @InicioMes
              AND Fecha <= @FinMes
        );

        -- Resultado 1: totales del mes
        SELECT
            @GastosDia AS GastosDia,
            @VentasDia AS VentasDia,
            @VentasDia - @GastosDia AS UtilidadDia,
            @GastosMes AS GastosMes,
            @VentasMes AS VentasMes,
            dbo.fn_TotalGastosPeriodoPorForma(@InicioMes, @FinMes, 'Efectivo') AS GastosEfectivoMes,
            dbo.fn_TotalGastosPeriodoPorForma(@InicioMes, @FinMes, 'Transferencia') AS GastosTransferenciaMes,
            dbo.fn_TotalVentasEfectivoPeriodo(@InicioMes, @FinMes) AS VentasEfectivoMes,
            dbo.fn_TotalVentasTransferenciaPeriodo(@InicioMes, @FinMes) AS VentasTransferenciaMes,
            @UtilidadMes AS ResultadoNetoMes,
            CASE WHEN @VentasMes > 0 THEN ROUND((@UtilidadMes / @VentasMes) * 100.0, 2) ELSE 0 END AS MargenMesPorcentaje,
            CASE WHEN @DiasConVenta > 0 THEN ROUND(@VentasMes / @DiasConVenta, 2) ELSE 0 END AS PromedioVentaDiaria,
            @DiasConVenta AS DiasConVenta,
            @DiasConGasto AS DiasConGasto,
            DAY(@FechaReferencia) AS DiaDelMes,
            DAY(@FinMes) AS DiasDelMes,
            dbo.fn_SaldoColchon() AS SaldoColchon;

        -- Resultado 2: serie diaria para gráficas
        DECLARE @Serie TABLE
        (
            Fecha DATE NOT NULL,
            Ventas DECIMAL(18,2) NOT NULL,
            Gastos DECIMAL(18,2) NOT NULL
        );

        DECLARE @Dia DATE = @InicioMes;
        WHILE @Dia <= @HastaSerie
        BEGIN
            INSERT INTO @Serie (Fecha, Ventas, Gastos)
            VALUES
            (
                @Dia,
                dbo.fn_TotalVentasPeriodo(@Dia, @Dia),
                dbo.fn_TotalGastosPeriodo(@Dia, @Dia)
            );
            SET @Dia = DATEADD(DAY, 1, @Dia);
        END;

        SELECT
            Fecha,
            Ventas,
            Gastos,
            Ventas - Gastos AS Utilidad
        FROM @Serie
        ORDER BY Fecha;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Totales_Periodo
    @Anio INT,
    @Mes INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @Desde DATE = DATEFROMPARTS(@Anio, @Mes, 1);
        DECLARE @Hasta DATE = EOMONTH(@Desde);

        SELECT
            dbo.fn_TotalVentasPeriodo(@Desde, @Hasta) AS TotalVentas,
            dbo.fn_TotalGastosPeriodo(@Desde, @Hasta) AS TotalGastos,
            dbo.fn_TotalVentasPeriodo(@Desde, @Hasta) - dbo.fn_TotalGastosPeriodo(@Desde, @Hasta) AS ResultadoNeto;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

-- ========== Cierres ==========
CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_Listar
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Anio, Mes, TotalVentas, TotalGastos, ResultadoNeto, ReservaSiguienteMes, FechaCierre, Estado,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.CierresMes
        ORDER BY Anio DESC, Mes DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_Obtener
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Anio, Mes, TotalVentas, TotalGastos, ResultadoNeto, ReservaSiguienteMes, FechaCierre, Estado,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.CierresMes
        WHERE Id = @Id;

        SELECT
            l.Id,
            l.CierreMesId,
            l.SocioId,
            s.Nombre AS SocioNombre,
            s.PorcentajeParticipacion,
            l.Monto,
            l.FechaCreacion,
            l.UsuarioCreacion,
            l.FechaActualizacion,
            l.UsuarioModificacion
        FROM dbo.LiquidacionesCierre l
        INNER JOIN dbo.Socios s ON s.Id = l.SocioId
        WHERE l.CierreMesId = @Id
        ORDER BY s.Nombre;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_ObtenerPorPeriodo
    @Anio INT,
    @Mes INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT Id, Anio, Mes, TotalVentas, TotalGastos, ResultadoNeto, ReservaSiguienteMes, FechaCierre, Estado,
               FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion
        FROM dbo.CierresMes
        WHERE Anio = @Anio AND Mes = @Mes;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_Eliminar
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.LiquidacionesCierre WHERE CierreMesId = @Id;
        DELETE FROM dbo.CierresMes WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_Insertar
    @Anio INT,
    @Mes INT,
    @TotalVentas DECIMAL(18,2),
    @TotalGastos DECIMAL(18,2),
    @ResultadoNeto DECIMAL(18,2),
    @ReservaSiguienteMes DECIMAL(18,2),
    @Estado VARCHAR(20),
    @UsuarioCreacion VARCHAR(50),
    @Liquidaciones dbo.LiquidacionCierreTipo READONLY,
    @NuevoId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Ids TABLE (Id UNIQUEIDENTIFIER);

        INSERT INTO dbo.CierresMes (Anio, Mes, TotalVentas, TotalGastos, ResultadoNeto, ReservaSiguienteMes, FechaCierre, Estado, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        OUTPUT INSERTED.Id INTO @Ids
        VALUES (@Anio, @Mes, @TotalVentas, @TotalGastos, @ResultadoNeto, @ReservaSiguienteMes, GETDATE(), @Estado, GETDATE(), @UsuarioCreacion, NULL, NULL);

        SELECT @NuevoId = Id FROM @Ids;

        INSERT INTO dbo.LiquidacionesCierre (CierreMesId, SocioId, Monto, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
        SELECT @NuevoId, SocioId, Monto, GETDATE(), @UsuarioCreacion, NULL, NULL
        FROM @Liquidaciones;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CierresMes_Reabrir
    @Id UNIQUEIDENTIFIER,
    @Estado VARCHAR(20),
    @UsuarioModificacion VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.CierresMes
        SET Estado = @Estado,
            FechaActualizacion = GETDATE(),
            UsuarioModificacion = @UsuarioModificacion
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ========== Seed ==========
CREATE OR ALTER PROCEDURE dbo.usp_Seed_DatosIniciales
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.CategoriasGasto)
        BEGIN
            INSERT INTO dbo.CategoriasGasto (Nombre, Activa, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion) VALUES
                ('Crema de leche', 1, GETDATE(), 'sistema', NULL, NULL),
                ('Minorista', 1, GETDATE(), 'sistema', NULL, NULL),
                ('Empaques', 1, GETDATE(), 'sistema', NULL, NULL),
                ('Otros', 1, GETDATE(), 'sistema', NULL, NULL);
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Socios)
        BEGIN
            INSERT INTO dbo.Socios (Nombre, PorcentajeParticipacion, Activo, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion) VALUES
                ('Iriana', 50, 1, GETDATE(), 'sistema', NULL, NULL),
                ('Sandra', 50, 1, GETDATE(), 'sistema', NULL, NULL);
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios)
        BEGIN
            INSERT INTO dbo.Usuarios (NombreUsuario, HashClave, Activo, FechaCreacion, UsuarioCreacion, FechaActualizacion, UsuarioModificacion)
            VALUES ('admin', 'CAMBIAR', 1, GETDATE(), 'sistema', NULL, NULL);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
