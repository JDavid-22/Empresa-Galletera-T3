USE CierreOT;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID('dbo.Detalleordensalida','U') IS NULL OR OBJECT_ID('OrdenPedido.dbo.opDisponibilidad','V') IS NULL
    THROW 51000,'Instale el esquema de CierreOT y el módulo de reservas de OrdenPedido en la misma instancia.',1;
IF COL_LENGTH('dbo.Ordentrabajo','OTOrigenID') IS NULL
    ALTER TABLE dbo.Ordentrabajo ADD OTOrigenID int NULL;
IF COL_LENGTH('dbo.Costosot','tarifa_hora') IS NULL
    ALTER TABLE dbo.Costosot ADD tarifa_hora decimal(10,2) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Ordentrabajo') AND name='UX_CierreOT_Origen')
    CREATE UNIQUE INDEX UX_CierreOT_Origen ON dbo.Ordentrabajo(OTOrigenID) WHERE OTOrigenID IS NOT NULL;
IF OBJECT_ID('dbo.HistorialCierre','U') IS NULL
    CREATE TABLE dbo.HistorialCierre(
        EventoID int IDENTITY PRIMARY KEY, OrdentrabajoID int NOT NULL REFERENCES dbo.Ordentrabajo,
        Evento nvarchar(40) NOT NULL, Fecha datetime2 NOT NULL DEFAULT SYSDATETIME(),
        Responsable sysname NOT NULL DEFAULT ORIGINAL_LOGIN(), Observacion nvarchar(250) NULL,
        Horas decimal(5,2) NULL, EstadoOT varchar(30) NOT NULL, EstadoEquipo varchar(20) NOT NULL
    );
IF OBJECT_ID('dbo.DevolucionCierre','U') IS NULL
    CREATE TABLE dbo.DevolucionCierre(
        EventoID int NOT NULL REFERENCES dbo.HistorialCierre,
        DetalleordensalidaID int NOT NULL REFERENCES dbo.Detalleordensalida,
        Cantidad int NOT NULL CHECK(Cantidad>0), PRIMARY KEY(EventoID,DetalleordensalidaID)
    );
IF DATABASE_PRINCIPAL_ID('CierreAlmacen') IS NULL CREATE ROLE CierreAlmacen;
IF DATABASE_PRINCIPAL_ID('CierreTecnico') IS NULL CREATE ROLE CierreTecnico;
IF DATABASE_PRINCIPAL_ID('CierreJefe') IS NULL CREATE ROLE CierreJefe;
GO
IF OBJECT_ID('dbo.cotSesion','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotSesion AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotSesion 
AS
BEGIN
 SET NOCOUNT ON;
 SELECT ORIGINAL_LOGIN() Responsable,
 CONVERT(bit,CASE WHEN IS_MEMBER('db_owner')=1 OR IS_MEMBER('CierreAlmacen')=1 THEN 1 ELSE 0 END) Almacen,
 CONVERT(bit,CASE WHEN IS_MEMBER('db_owner')=1 OR IS_MEMBER('CierreTecnico')=1 THEN 1 ELSE 0 END) Tecnico,
 CONVERT(bit,CASE WHEN IS_MEMBER('db_owner')=1 OR IS_MEMBER('CierreJefe')=1 THEN 1 ELSE 0 END) Jefe;
END;
GO
GRANT EXECUTE ON dbo.cotSesion TO CierreAlmacen;
GRANT EXECUTE ON dbo.cotSesion TO CierreTecnico;
GRANT EXECUTE ON dbo.cotSesion TO CierreJefe;
GO
IF OBJECT_ID('dbo.cotBandeja','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotBandeja AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotBandeja @Area varchar(10)
AS
BEGIN
 SET NOCOUNT ON;
 SELECT o.OrdentrabajoID Origen, ISNULL(t.OrdentrabajoID,0) LocalID, o.Codigo OT, e.Nombre Equipo,
 ISNULL(t.estado,'Asignada') Estado, ISNULL(h.Revision,0) Revision
 FROM OrdenPedido.dbo.Ordentrabajo o JOIN OrdenPedido.dbo.Equipo e ON e.EquipoID=o.EquipoID
 LEFT JOIN dbo.Ordentrabajo t ON t.OTOrigenID=o.OrdentrabajoID
 OUTER APPLY (SELECT MAX(EventoID) Revision FROM dbo.HistorialCierre WHERE OrdentrabajoID=t.OrdentrabajoID) h
 WHERE (@Area='Almacen' AND o.Estado='Asignada' AND (t.OrdentrabajoID IS NULL OR t.estado='Despachada'))
 OR (@Area='Tecnico' AND t.estado IN ('Despachada','En ejecución'))
 OR (@Area='Jefe' AND t.estado IN ('Por validar','Conforme','Cerrada'))
 ORDER BY o.FechaProgramada,o.Codigo;
END;
GO
GRANT EXECUTE ON dbo.cotBandeja TO CierreAlmacen;
GRANT EXECUTE ON dbo.cotBandeja TO CierreTecnico;
GRANT EXECUTE ON dbo.cotBandeja TO CierreJefe;
GO
IF OBJECT_ID('dbo.cotPedidos','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotPedidos AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotPedidos @Origen int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT OrdenpedidoID Id,Codigo,Estado FROM OrdenPedido.dbo.Ordenpedido
 WHERE OrdentrabajoID=@Origen AND Habilitada=1 AND Estado IN ('Pendiente','En espera de compra') ORDER BY OrdenpedidoID;
END;
GO
GRANT EXECUTE ON dbo.cotPedidos TO CierreAlmacen;
GO
IF OBJECT_ID('dbo.cotPreparacion','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotPreparacion AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotPreparacion @Origen int,@Pedido int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT c.ComponenteID Id,c.Codigo,c.Descripcion,c.UnidadMedida Unidad,
 CAST(ISNULL(d.CantidadRequerida,0) AS int) Cantidad,
 a.Disponible+ISNULL(d.CantidadRequerida,0) Disponible, l.costo_unitario Costo
 FROM OrdenPedido.dbo.Ordentrabajo o JOIN OrdenPedido.dbo.Equipo e ON e.EquipoID=o.EquipoID
 CROSS JOIN OrdenPedido.dbo.Componente c JOIN OrdenPedido.dbo.opDisponibilidad a ON a.ComponenteID=c.ComponenteID
 LEFT JOIN dbo.Equipo le ON le.codigo=e.Codigo
 LEFT JOIN dbo.Componente l ON l.codigo=c.Codigo AND l.EquipoID=le.EquipoID
 LEFT JOIN OrdenPedido.dbo.ComponenteOrdenPedido d ON d.ComponenteID=c.ComponenteID AND d.OrdenpedidoID=@Pedido
 WHERE o.OrdentrabajoID=@Origen AND ((@Pedido IS NULL AND l.ComponenteID IS NOT NULL) OR
 (d.ComponenteID IS NOT NULL AND EXISTS(SELECT 1 FROM OrdenPedido.dbo.Ordenpedido p WHERE p.OrdenpedidoID=@Pedido
 AND p.OrdentrabajoID=@Origen AND p.Estado='Pendiente' AND p.Habilitada=1))) ORDER BY c.Codigo;
END;
GO
GRANT EXECUTE ON dbo.cotPreparacion TO CierreAlmacen;
GO
IF OBJECT_ID('dbo.cotDetalle','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotDetalle AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotDetalle @OT int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT d.DetalleordensalidaID Id,s.OrdensalidaID Salida,s.fecha_despacho Fecha,p.codigo Pedido,
 c.codigo Componente,c.descripcion Descripcion,d.cantidad_entregada Entregado,d.cantidad_devuelta Devuelto,
 d.costo_unitario Costo,d.subtotal Neto
 FROM dbo.Ordensalida s JOIN dbo.Detalleordensalida d ON d.OrdensalidaID=s.OrdensalidaID
 JOIN dbo.Componente c ON c.ComponenteID=d.ComponenteID LEFT JOIN dbo.Ordenpedido p ON p.OrdenpedidoID=s.OrdenpedidoID
 WHERE s.OrdentrabajoID=@OT ORDER BY s.OrdensalidaID,d.DetalleordensalidaID;
END;
GO
GRANT EXECUTE ON dbo.cotDetalle TO CierreAlmacen;
GRANT EXECUTE ON dbo.cotDetalle TO CierreTecnico;
GRANT EXECUTE ON dbo.cotDetalle TO CierreJefe;
GO
IF OBJECT_ID('dbo.cotInforme','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotInforme AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotInforme @OT int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT t.estado Estado,t.fecha_inicio_real Inicio,t.fecha_fin_real Fin,t.horas_hombre Horas,
 c.tarifa_hora Tarifa,c.costo_componentes Componentes,c.costo_mano_obra ManoObra,c.costo_total Total,c.fecha_consolidacion Cierre
 FROM dbo.Ordentrabajo t LEFT JOIN dbo.Costosot c ON c.OrdentrabajoID=t.OrdentrabajoID WHERE t.OrdentrabajoID=@OT;
END;
GO
GRANT EXECUTE ON dbo.cotInforme TO CierreAlmacen;
GRANT EXECUTE ON dbo.cotInforme TO CierreTecnico;
GRANT EXECUTE ON dbo.cotInforme TO CierreJefe;
GO
IF OBJECT_ID('dbo.cotHistorial','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotHistorial AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotHistorial @OT int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT Fecha,Responsable,Evento,EstadoOT,EstadoEquipo,Observacion,Horas
 FROM dbo.HistorialCierre WHERE OrdentrabajoID=@OT ORDER BY EventoID;
END;
GO
GRANT EXECUTE ON dbo.cotHistorial TO CierreAlmacen;
GRANT EXECUTE ON dbo.cotHistorial TO CierreTecnico;
GRANT EXECUTE ON dbo.cotHistorial TO CierreJefe;
GO
IF OBJECT_ID('dbo.cotDespachar','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotDespachar AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotDespachar @Origen int,@Revision int,@Pedido int=NULL,@Detalle xml,@Nota varchar(200)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @lineas TABLE(Id int PRIMARY KEY,Cantidad int NOT NULL CHECK(Cantidad>0));
 INSERT @lineas SELECT n.value('@id','int'),n.value('@cantidad','int') FROM @Detalle.nodes('/detalle/item') x(n);
 IF NOT EXISTS(SELECT 1 FROM @lineas) THROW 51001,'Seleccione al menos un componente con cantidad positiva.',1;
 DECLARE @lock int;
 EXEC @lock=OrdenPedido.sys.sp_getapplock @Resource='OrdenPedido.Confirmar',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
 IF @lock<0 THROW 51002,'El inventario está ocupado. Actualice la bandeja.',1;
 DECLARE @ot int,@equipo int,@tipo int,@fecha date,@codigoEquipo varchar(50),@nombreTipo varchar(40);
 SELECT @fecha=o.FechaProgramada,@codigoEquipo=e.Codigo,@nombreTipo=o.TipoMantenimiento
  FROM OrdenPedido.dbo.Ordentrabajo o WITH(UPDLOCK,HOLDLOCK) JOIN OrdenPedido.dbo.Equipo e ON e.EquipoID=o.EquipoID
  WHERE o.OrdentrabajoID=@Origen AND o.Estado='Asignada';
 IF @fecha IS NULL THROW 51003,'La OT ya no está disponible para despacho.',1;
 SELECT @ot=OrdentrabajoID FROM dbo.Ordentrabajo WITH(UPDLOCK,HOLDLOCK) WHERE OTOrigenID=@Origen;
 IF ISNULL((SELECT MAX(EventoID) FROM dbo.HistorialCierre WHERE OrdentrabajoID=@ot),0)<>@Revision
  THROW 51004,'Otra persona actualizó la OT. Recargue la bandeja.',1;
 IF @ot IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Ordentrabajo WHERE OrdentrabajoID=@ot AND estado='Despachada')
  THROW 51005,'La intervención ya comenzó.',1;
 SELECT @equipo=EquipoID FROM dbo.Equipo WHERE codigo=@codigoEquipo;
 IF @equipo IS NULL THROW 51006,'Registre el equipo en CierreOT con el código que tiene en OrdenPedido.',1;
 SELECT @tipo=MIN(TipoordentrabajoID) FROM dbo.Tipoordentrabajo WHERE nombre=@nombreTipo;
 IF @tipo IS NULL THROW 51007,'Falta el tipo de mantenimiento de la OT en el catálogo de CierreOT.',1;
 
 DECLARE @pedidoLocal int, @codigoPedido varchar(20);
 IF @Pedido IS NOT NULL
 BEGIN
  SELECT @codigoPedido=Codigo FROM OrdenPedido.dbo.Ordenpedido WITH(UPDLOCK,HOLDLOCK)
  WHERE OrdenpedidoID=@Pedido AND OrdentrabajoID=@Origen AND Habilitada=1 AND Estado='Pendiente';
  IF @codigoPedido IS NULL THROW 51008,'El pedido no tiene una reserva pendiente para esta OT.',1;
  IF EXISTS(SELECT Id,Cantidad FROM @lineas EXCEPT SELECT ComponenteID,CantidadRequerida FROM OrdenPedido.dbo.ComponenteOrdenPedido WHERE OrdenpedidoID=@Pedido)
  OR EXISTS(SELECT ComponenteID,CantidadRequerida FROM OrdenPedido.dbo.ComponenteOrdenPedido WHERE OrdenpedidoID=@Pedido EXCEPT SELECT Id,Cantidad FROM @lineas)
  THROW 51009,'El despacho debe coincidir con todas las cantidades reservadas.',1;
  SELECT @pedidoLocal=OrdenpedidoID FROM dbo.Ordenpedido WHERE codigo=@codigoPedido;
  IF @pedidoLocal IS NULL
  BEGIN
   INSERT dbo.Ordenpedido(codigo,fecha_pedido,observacion,estado) SELECT Codigo,FechaHora,LEFT(Observacion,200),'Despachado'
    FROM OrdenPedido.dbo.Ordenpedido WHERE OrdenpedidoID=@Pedido;
   SET @pedidoLocal=SCOPE_IDENTITY();
  END
  ELSE UPDATE dbo.Ordenpedido SET estado='Despachado' WHERE OrdenpedidoID=@pedidoLocal;
 END
 ELSE IF @ot IS NOT NULL OR EXISTS(SELECT 1 FROM OrdenPedido.dbo.Ordenpedido WHERE OrdentrabajoID=@Origen AND Habilitada=1)
  THROW 51010,'La salida manual requiere una OT sin pedido vinculado ni despacho previo.',1;
 
 IF EXISTS(SELECT 1 FROM @lineas i LEFT JOIN OrdenPedido.dbo.Componente c ON c.ComponenteID=i.Id
  LEFT JOIN dbo.Componente l ON l.codigo=c.Codigo AND l.EquipoID=@equipo
  WHERE l.ComponenteID IS NULL OR l.costo_unitario<0)
  THROW 51011,'Falta el componente o su costo en el catálogo del equipo en CierreOT.',1;
 IF EXISTS(SELECT 1 FROM @lineas i JOIN OrdenPedido.dbo.opDisponibilidad a WITH(HOLDLOCK) ON a.ComponenteID=i.Id
  WHERE i.Cantidad>a.Disponible+CASE WHEN @Pedido IS NULL THEN 0 ELSE i.Cantidad END OR i.Cantidad>a.StockActual)
  THROW 51012,'Stock insuficiente: despacho bloqueado.',1;
 IF @ot IS NULL
 BEGIN
  INSERT dbo.Ordentrabajo(EquipoID,OrdenpedidoID,fecha_programada,TipoordentrabajoID,estado,OTOrigenID)
  VALUES(@equipo,@pedidoLocal,@fecha,@tipo,'Despachada',@Origen);
  SET @ot=SCOPE_IDENTITY();
 END;
 INSERT dbo.Ordensalida(OrdenpedidoID,fecha_despacho,OrdentrabajoID,observacion)
  VALUES(@pedidoLocal,GETDATE(),@ot,@Nota);
 DECLARE @salida int=SCOPE_IDENTITY();
 INSERT dbo.Detalleordensalida(ComponenteID,cantidad_entregada,OrdensalidaID,cantidad_devuelta,costo_unitario,subtotal)
  SELECT l.ComponenteID,i.Cantidad,@salida,0,l.costo_unitario,l.costo_unitario*i.Cantidad
  FROM @lineas i JOIN OrdenPedido.dbo.Componente c ON c.ComponenteID=i.Id JOIN dbo.Componente l ON l.codigo=c.Codigo;
 UPDATE c SET StockActual=StockActual-i.Cantidad FROM OrdenPedido.dbo.Componente c JOIN @lineas i ON i.Id=c.ComponenteID;
 UPDATE l SET stock_actual=c.StockActual FROM dbo.Componente l JOIN OrdenPedido.dbo.Componente c ON c.Codigo=l.codigo JOIN @lineas i ON i.Id=c.ComponenteID;
 IF @Pedido IS NOT NULL UPDATE OrdenPedido.dbo.Ordenpedido SET Estado='Despachado' WHERE OrdenpedidoID=@Pedido;
 INSERT dbo.HistorialCierre(OrdentrabajoID,Evento,Observacion,EstadoOT,EstadoEquipo)
  SELECT @ot,'Salida registrada',CONCAT('Salida ',@salida,' ',@Nota),'Despachada',estado FROM dbo.Equipo WHERE EquipoID=@equipo;
 SELECT @salida Salida,@ot OT;
 COMMIT;
 END TRY
 BEGIN CATCH
 IF XACT_STATE()<>0 ROLLBACK;
 THROW;
 END CATCH;
END;
GO
GRANT EXECUTE ON dbo.cotDespachar TO CierreAlmacen;
GO
IF OBJECT_ID('dbo.cotIntervenir','P') IS NULL EXEC ('CREATE PROCEDURE dbo.cotIntervenir AS RETURN 0');
GO
ALTER PROCEDURE dbo.cotIntervenir @OT int,@Revision int,@Accion varchar(12),@Nota varchar(250)=NULL,@Horas decimal(5,2)=NULL,@Tarifa decimal(10,2)=NULL,@Detalle xml=NULL
AS
BEGIN
 SET NOCOUNT ON;
 IF IS_MEMBER('db_owner')<>1 AND
 ((@Accion IN ('Iniciar','Finalizar') AND ISNULL(IS_MEMBER('CierreTecnico'),0)<>1)
 OR (@Accion IN ('Aprobar','Reabrir','Cerrar') AND ISNULL(IS_MEMBER('CierreJefe'),0)<>1))
 THROW 51030,'Su rol no permite esta acción.',1;
 SET XACT_ABORT ON;
 BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @origen int,@estado varchar(30),@equipo int,@horasPrevias decimal(5,2),@evento nvarchar(40);
 SELECT @origen=OTOrigenID,@estado=estado,@equipo=EquipoID,@horasPrevias=ISNULL(horas_hombre,0)
  FROM dbo.Ordentrabajo WITH(UPDLOCK,HOLDLOCK) WHERE OrdentrabajoID=@OT;
 IF @origen IS NULL THROW 51020,'Seleccione una OT del módulo de cierre.',1;
 IF ISNULL((SELECT MAX(EventoID) FROM dbo.HistorialCierre WHERE OrdentrabajoID=@OT),0)<>@Revision
  THROW 51004,'Otra persona actualizó la OT. Recargue la bandeja.',1;
 IF @estado='Cerrada' THROW 51021,'La OT ya está cerrada.',1;
 DECLARE @devoluciones TABLE(Id int PRIMARY KEY,Cantidad int NOT NULL CHECK(Cantidad>0));
 IF @Accion='Iniciar' AND @estado='Despachada'
 BEGIN
  UPDATE OrdenPedido.dbo.Ordentrabajo SET Estado='En ejecución' WHERE OrdentrabajoID=@origen AND Estado='Asignada';
  IF @@ROWCOUNT<>1 THROW 51022,'La OT de origen ya no está asignada.',1;
  IF EXISTS(SELECT 1 FROM OrdenPedido.dbo.Ordenpedido WHERE OrdentrabajoID=@origen AND Habilitada=1 AND Estado IN ('Pendiente','En espera de compra'))
  THROW 51023,'La OT tiene pedidos pendientes de despacho o compra.',1;
  SET @estado='En ejecución'; SET @evento='Inicio de intervención';
  UPDATE dbo.Ordentrabajo SET fecha_inicio_real=GETDATE() WHERE OrdentrabajoID=@OT;
 END
 ELSE IF @Accion='Finalizar' AND @estado='En ejecución'
 BEGIN
  IF @Horas IS NULL OR @Horas<=0 OR @Horas+@horasPrevias>999.99 OR NULLIF(LTRIM(RTRIM(@Nota)),'') IS NULL
  THROW 51024,'Registre el trabajo realizado y horas reales positivas (máximo acumulado 999,99).',1;
  INSERT @devoluciones SELECT n.value('@id','int'),n.value('@cantidad','int') FROM @Detalle.nodes('/detalle/item') x(n);
  IF EXISTS(SELECT 1 FROM @devoluciones i LEFT JOIN dbo.Detalleordensalida d ON d.DetalleordensalidaID=i.Id
  LEFT JOIN dbo.Ordensalida s ON s.OrdensalidaID=d.OrdensalidaID WHERE s.OrdentrabajoID IS NULL OR s.OrdentrabajoID<>@OT OR i.Cantidad>d.cantidad_entregada-d.cantidad_devuelta)
  THROW 51025,'La devolución excede lo entregado o pertenece a otra OT.',1;
  IF EXISTS(SELECT 1 FROM @devoluciones i JOIN dbo.Detalleordensalida d ON d.DetalleordensalidaID=i.Id
  JOIN dbo.Componente l ON l.ComponenteID=d.ComponenteID LEFT JOIN OrdenPedido.dbo.Componente c ON c.Codigo=l.codigo WHERE c.ComponenteID IS NULL)
  THROW 51026,'No se encontró el componente en el inventario de origen.',1;
  UPDATE d SET cantidad_devuelta=cantidad_devuelta+i.Cantidad,subtotal=(cantidad_entregada-cantidad_devuelta-i.Cantidad)*costo_unitario
  FROM dbo.Detalleordensalida d JOIN @devoluciones i ON i.Id=d.DetalleordensalidaID;
  ;WITH cantidades AS (
  SELECT l.codigo,SUM(i.Cantidad) Cantidad FROM @devoluciones i JOIN dbo.Detalleordensalida d ON d.DetalleordensalidaID=i.Id
  JOIN dbo.Componente l ON l.ComponenteID=d.ComponenteID GROUP BY l.codigo)
  UPDATE c SET StockActual=StockActual+i.Cantidad FROM OrdenPedido.dbo.Componente c JOIN cantidades i ON i.codigo=c.Codigo;
  UPDATE l SET stock_actual=c.StockActual FROM dbo.Componente l JOIN OrdenPedido.dbo.Componente c ON c.Codigo=l.codigo
  WHERE EXISTS(SELECT 1 FROM @devoluciones i JOIN dbo.Detalleordensalida d ON d.DetalleordensalidaID=i.Id WHERE d.ComponenteID=l.ComponenteID);
  UPDATE dbo.Ordentrabajo SET fecha_fin_real=GETDATE(),horas_hombre=@horasPrevias+@Horas,observaciones=@Nota WHERE OrdentrabajoID=@OT;
  SET @estado='Por validar'; SET @evento='Fin de intervención';
 END
 ELSE IF @Accion IN ('Aprobar','Reabrir') AND @estado='Por validar'
 BEGIN
  IF NULLIF(LTRIM(RTRIM(@Nota)),'') IS NULL THROW 51027,'Describa el resultado de la prueba de funcionamiento.',1;
  IF @Accion='Aprobar' BEGIN SET @estado='Conforme'; SET @evento='Prueba conforme'; END
  ELSE BEGIN SET @estado='En ejecución'; SET @evento='Prueba no conforme';
   UPDATE dbo.Ordentrabajo SET fecha_fin_real=NULL WHERE OrdentrabajoID=@OT; END;
 END
 ELSE IF @Accion='Cerrar' AND @estado='Conforme'
 BEGIN
  IF @Tarifa IS NULL OR @Tarifa<=0 THROW 51028,'Indique una tarifa por hora positiva.',1;
  DECLARE @material decimal(10,2), @mano decimal(10,2)=ROUND(@horasPrevias*@Tarifa,2);
  SELECT @material=ISNULL(SUM(d.subtotal),0) FROM dbo.Detalleordensalida d JOIN dbo.Ordensalida s ON s.OrdensalidaID=d.OrdensalidaID WHERE s.OrdentrabajoID=@OT;
  INSERT dbo.Costosot(OrdentrabajoID,costo_componentes,costo_mano_obra,costo_total,fecha_consolidacion,tarifa_hora)
  VALUES(@OT,@material,@mano,@material+@mano,GETDATE(),@Tarifa);
  UPDATE dbo.Equipo SET estado='Operativa' WHERE EquipoID=@equipo;
  UPDATE e SET Estado='Operativa' FROM OrdenPedido.dbo.Equipo e JOIN OrdenPedido.dbo.Ordentrabajo o ON o.EquipoID=e.EquipoID WHERE o.OrdentrabajoID=@origen;
  SET @estado='Cerrada'; SET @evento='Consolidación y cierre';
 END
 ELSE THROW 51029,'Acción incompatible con el estado actual de la OT.',1;
 UPDATE dbo.Ordentrabajo SET estado=@estado WHERE OrdentrabajoID=@OT;
 UPDATE OrdenPedido.dbo.Ordentrabajo SET Estado=@estado WHERE OrdentrabajoID=@origen;
 INSERT dbo.HistorialCierre(OrdentrabajoID,Evento,Observacion,Horas,EstadoOT,EstadoEquipo)
  SELECT @OT,@evento,@Nota,CASE WHEN @Accion='Finalizar' THEN @Horas END,@estado,estado FROM dbo.Equipo WHERE EquipoID=@equipo;
 DECLARE @eventoId int=SCOPE_IDENTITY();
 INSERT dbo.DevolucionCierre(EventoID,DetalleordensalidaID,Cantidad) SELECT @eventoId,Id,Cantidad FROM @devoluciones;
 COMMIT;
 END TRY
 BEGIN CATCH
 IF XACT_STATE()<>0 ROLLBACK;
 THROW;
 END CATCH;
END;
GO
GRANT EXECUTE ON dbo.cotIntervenir TO CierreTecnico;
GRANT EXECUTE ON dbo.cotIntervenir TO CierreJefe;
GO
-- Firma de los módulos que cruzan de base. Los usuarios de la aplicación reciben EXECUTE en CierreOT.
-- La clave privada temporal se elimina después de firmar.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
USE OrdenPedido;
IF DATABASE_PRINCIPAL_ID('cotFirmaUsuario') IS NOT NULL DROP USER cotFirmaUsuario;
IF CERT_ID('cotFirmaModulos') IS NOT NULL DROP CERTIFICATE cotFirmaModulos;
USE CierreOT;
IF CERT_ID('cotFirmaModulos') IS NOT NULL DROP CERTIFICATE cotFirmaModulos;
DECLARE @clave nvarchar(100)=CONCAT(NEWID(),NEWID()), @cmd nvarchar(max);
SET @cmd='CREATE CERTIFICATE cotFirmaModulos ENCRYPTION BY PASSWORD='+QUOTENAME(@clave,'''')+
 ' WITH SUBJECT=''Acceso de procedimientos de cierre a inventario'', EXPIRY_DATE=''20991231''';
EXEC(@cmd);
DECLARE @publica varbinary(max)=CERTENCODED(CERT_ID('cotFirmaModulos'));
SET @cmd='USE OrdenPedido; CREATE CERTIFICATE cotFirmaModulos FROM BINARY='+CONVERT(varchar(max),@publica,1);
EXEC(@cmd);
USE OrdenPedido;
CREATE USER cotFirmaUsuario FROM CERTIFICATE cotFirmaModulos;
GRANT SELECT ON dbo.Ordentrabajo TO cotFirmaUsuario;
GRANT SELECT ON dbo.Ordenpedido TO cotFirmaUsuario;
GRANT SELECT ON dbo.Equipo TO cotFirmaUsuario;
GRANT SELECT ON dbo.Componente TO cotFirmaUsuario;
GRANT SELECT ON dbo.ComponenteOrdenPedido TO cotFirmaUsuario;
GRANT SELECT ON dbo.opDisponibilidad TO cotFirmaUsuario;
GRANT UPDATE ON dbo.Ordentrabajo (Estado) TO cotFirmaUsuario;
GRANT UPDATE ON dbo.Ordenpedido (Estado) TO cotFirmaUsuario;
GRANT UPDATE ON dbo.Equipo (Estado) TO cotFirmaUsuario;
GRANT UPDATE ON dbo.Componente (StockActual) TO cotFirmaUsuario;
USE CierreOT;
SET @cmd='ADD SIGNATURE TO dbo.cotBandeja BY CERTIFICATE cotFirmaModulos WITH PASSWORD='+QUOTENAME(@clave,''''); EXEC(@cmd);
SET @cmd='ADD SIGNATURE TO dbo.cotPedidos BY CERTIFICATE cotFirmaModulos WITH PASSWORD='+QUOTENAME(@clave,''''); EXEC(@cmd);
SET @cmd='ADD SIGNATURE TO dbo.cotPreparacion BY CERTIFICATE cotFirmaModulos WITH PASSWORD='+QUOTENAME(@clave,''''); EXEC(@cmd);
SET @cmd='ADD SIGNATURE TO dbo.cotDespachar BY CERTIFICATE cotFirmaModulos WITH PASSWORD='+QUOTENAME(@clave,''''); EXEC(@cmd);
SET @cmd='ADD SIGNATURE TO dbo.cotIntervenir BY CERTIFICATE cotFirmaModulos WITH PASSWORD='+QUOTENAME(@clave,''''); EXEC(@cmd);
ALTER CERTIFICATE cotFirmaModulos REMOVE PRIVATE KEY;
COMMIT;
GO
