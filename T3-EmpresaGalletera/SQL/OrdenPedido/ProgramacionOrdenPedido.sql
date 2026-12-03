USE [OrdenPedido];
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
-- Instalación aditiva y repetible, compatible con SQL Server 2012.
IF OBJECT_ID('dbo.opDisponibilidad','V') IS NULL EXEC ('CREATE VIEW dbo.opDisponibilidad AS SELECT 1 AS Temporal');
GO
ALTER VIEW dbo.opDisponibilidad AS
SELECT c.ComponenteID,c.Codigo,c.Descripcion,c.UnidadMedida,c.StockActual,
       CONVERT(bigint,c.StockActual) - ISNULL(r.Reservado,0) AS Disponible
FROM dbo.Componente c
LEFT JOIN (
    SELECT d.ComponenteID,SUM(CONVERT(bigint,d.CantidadRequerida)) AS Reservado
    FROM dbo.ComponenteOrdenPedido d JOIN dbo.Ordenpedido op ON op.OrdenpedidoID = d.OrdenpedidoID
    WHERE op.Habilitada = 1 AND op.Estado = 'Pendiente' GROUP BY d.ComponenteID
) r ON r.ComponenteID = c.ComponenteID;
GO
IF OBJECT_ID('dbo.opListarOTAsignadas','P') IS NULL EXEC ('CREATE PROCEDURE dbo.opListarOTAsignadas AS RETURN 0');
GO
ALTER PROCEDURE dbo.opListarOTAsignadas
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ot.OrdentrabajoID, ot.Codigo, ot.TipoMantenimiento, ot.FechaProgramada,
           e.Codigo + ' - ' + e.Nombre AS Equipo, e.LineaProduccion
    FROM dbo.Ordentrabajo ot JOIN dbo.Equipo e ON e.EquipoID = ot.EquipoID
    WHERE ot.Estado = 'Asignada' ORDER BY ot.FechaProgramada, ot.Codigo;
END;
GO
IF OBJECT_ID('dbo.opListarComponentes','P') IS NULL EXEC ('CREATE PROCEDURE dbo.opListarComponentes AS RETURN 0');
GO
ALTER PROCEDURE dbo.opListarComponentes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ComponenteID, Codigo, Descripcion, UnidadMedida, StockActual, Disponible
    FROM dbo.opDisponibilidad ORDER BY Descripcion, Codigo;
END;
GO
IF OBJECT_ID('dbo.opListarReprogramaciones','P') IS NULL EXEC ('CREATE PROCEDURE dbo.opListarReprogramaciones AS RETURN 0');
GO
ALTER PROCEDURE dbo.opListarReprogramaciones
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.Codigo AS Solicitud, ot.Codigo AS OT, e.Nombre AS Equipo,
           op.Codigo AS Pedido, c.Codigo AS Compra, r.FechaSolicitud AS [Fecha de solicitud],
           ot.FechaProgramada AS [Fecha programada], r.NuevaFechaPropuesta AS [Fecha propuesta], r.Motivo
    FROM dbo.SolicitudReprogramacion r
    JOIN dbo.Ordentrabajo ot ON ot.OrdentrabajoID = r.OrdentrabajoID
    JOIN dbo.Equipo e ON e.EquipoID = ot.EquipoID
    JOIN dbo.SolicitudDeCompra c ON c.SolicitudDeCompraID = r.SolicitudDeCompraID
    JOIN dbo.Ordenpedido op ON op.OrdenpedidoID = c.OrdenpedidoID
    WHERE r.Estado = 'Pendiente' ORDER BY r.FechaSolicitud DESC, r.SolicitudReprogramacionID DESC;
END;
GO
IF OBJECT_ID('dbo.opRegistrarPedido','P') IS NULL EXEC ('CREATE PROCEDURE dbo.opRegistrarPedido AS RETURN 0');
GO
ALTER PROCEDURE dbo.opRegistrarPedido
    @OT int, @Detalle xml, @Observacion varchar(250), @Compra bit,
    @Motivo varchar(200), @NuevaFecha datetime, @Referencia varchar(17)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @items TABLE (Id int PRIMARY KEY, Cantidad int NOT NULL CHECK (Cantidad > 0));
    INSERT @items SELECT n.value('@id','int'), n.value('@cantidad','int')
    FROM @Detalle.nodes('/detalle/item') AS x(n);
    IF NOT EXISTS (SELECT 1 FROM @items) THROW 50001, 'Agregue al menos un componente.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
        -- Serializa las confirmaciones para que dos técnicos no reserven las mismas unidades.
        DECLARE @bloqueo int;
        EXEC @bloqueo = sys.sp_getapplock @Resource = 'OrdenPedido.Confirmar',
             @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @bloqueo < 0 THROW 50002, 'Almacén ocupado. Intente confirmar nuevamente.', 1;

        DECLARE @id int, @fechaOT datetime, @ahora datetime = GETDATE(),
                @codigo varchar(20) = 'OP-' + @Referencia, @estado varchar(25);
        SELECT @id = OrdenpedidoID, @estado = Estado FROM dbo.Ordenpedido WHERE Codigo = @codigo;
        IF @id IS NULL
        BEGIN
            SELECT @fechaOT = FechaProgramada FROM dbo.Ordentrabajo WITH (UPDLOCK,HOLDLOCK)
            WHERE OrdentrabajoID = @OT AND Estado = 'Asignada';
            IF @fechaOT IS NULL THROW 50003, 'La OT ya no está asignada.', 1;
            IF EXISTS (SELECT 1 FROM @items i LEFT JOIN dbo.opDisponibilidad d WITH (HOLDLOCK)
                       ON i.Id = d.ComponenteID WHERE d.ComponenteID IS NULL)
                THROW 50004, 'Un componente ya no existe.', 1;
            DECLARE @falta bit = 0;
            IF EXISTS (SELECT 1 FROM @items i JOIN dbo.opDisponibilidad d WITH (HOLDLOCK)
                       ON i.Id = d.ComponenteID WHERE i.Cantidad > d.Disponible)
                SET @falta = 1;
            IF @falta <> @Compra THROW 50005, 'La disponibilidad cambió. Actualice y vuelva a confirmar.', 1;
            IF @Compra = 1 AND (@NuevaFecha IS NULL OR @NuevaFecha <= @fechaOT OR @NuevaFecha <= @ahora
                OR NULLIF(LTRIM(RTRIM(@Motivo)), '') IS NULL)
                THROW 50006, 'Indique un motivo y una fecha futura posterior a la fecha de la OT.', 1;

            SET @estado = CASE WHEN @Compra = 1 THEN 'En espera de compra' ELSE 'Pendiente' END;
            INSERT dbo.Ordenpedido (Codigo,OrdentrabajoID,FechaHora,Estado,Observacion,Habilitada)
            VALUES (@codigo,@OT,@ahora,@estado,@Observacion,1);
            SET @id = CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.ComponenteOrdenPedido (OrdenpedidoID,ComponenteID,CantidadRequerida)
            SELECT @id,Id,Cantidad FROM @items;
            IF @Compra = 1
            BEGIN
                INSERT dbo.SolicitudDeCompra (OrdenpedidoID,Codigo,FechaSolicitud,Motivo,Estado)
                VALUES (@id,'SC-' + @Referencia,@ahora,@Motivo,'Pendiente');
                DECLARE @solicitud int = CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.SolicitudReprogramacion
                    (OrdentrabajoID,Codigo,SolicitudDeCompraID,FechaSolicitud,NuevaFechaPropuesta,Motivo,Estado)
                VALUES (@OT,'SR-' + @Referencia,@solicitud,@ahora,@NuevaFecha,@Motivo,'Pendiente');
            END;
        END;
        COMMIT;
        SELECT @codigo AS Codigo, @estado AS Estado;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
