IF OBJECT_ID(N'dbo.fn_PeriodoCerrado', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_PeriodoCerrado;
GO

IF OBJECT_ID(N'dbo.usp_CierresMes_VistaPrevia', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_CierresMes_VistaPrevia;
GO

IF OBJECT_ID(N'dbo.usp_CierresMes_Generar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_CierresMes_Generar;
GO

IF TYPE_ID(N'dbo.LiquidacionCierreTipo') IS NULL
BEGIN
    CREATE TYPE dbo.LiquidacionCierreTipo AS TABLE
    (
        SocioId UNIQUEIDENTIFIER NOT NULL,
        Monto DECIMAL(18,2) NOT NULL
    );
END
GO
