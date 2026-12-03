USE [CierreOT];
GO
-- Solo para una base nueva. Ejecutar con sqlcmd -b.
/* Create Tables */

CREATE TABLE [Componente]
(
	[ComponenteID] int NOT NULL IDENTITY (1, 1),
	[codigo] varchar(20) NOT NULL,
	[EquipoID] int NOT NULL,
	[descripcion] varchar(100) NOT NULL,
	[unidad_medida] varchar(20) NOT NULL,
	[stock_actual] int NOT NULL,
	[stock_minimo] int NOT NULL,
	[costo_unitario] decimal(10,2) NOT NULL
)
GO

CREATE TABLE [Costosot]
(
	[CostosotID] int NOT NULL IDENTITY (1, 1),
	[costo_componentes] decimal(10,2) NOT NULL,
	[OrdentrabajoID] int NOT NULL,
	[costo_mano_obra] decimal(10,2) NOT NULL,
	[costo_total] decimal(10,2) NOT NULL,
	[fecha_consolidacion] datetime NOT NULL
)
GO

CREATE TABLE [Detalleordensalida]
(
	[DetalleordensalidaID] int NOT NULL IDENTITY (1, 1),
	[ComponenteID] int NOT NULL,
	[cantidad_entregada] int NOT NULL,
	[OrdensalidaID] int NOT NULL,
	[cantidad_devuelta] int NOT NULL DEFAULT 0,
	[costo_unitario] decimal(10,2) NOT NULL,
	[subtotal] decimal(10,2) NOT NULL
)
GO

CREATE TABLE [Equipo]
(
	[EquipoID] int NOT NULL IDENTITY (1, 1),
	[codigo] varchar(20) NOT NULL,
	[nombre] varchar(100) NOT NULL,
	[modelo] varchar(50) NOT NULL,
	[serie] varchar(50) NULL,
	[ubicacion] varchar(100) NOT NULL,
	[estado] varchar(20) NOT NULL DEFAULT 'Operativa'
)
GO

CREATE TABLE [Ordenpedido]
(
	[OrdenpedidoID] int NOT NULL IDENTITY (1, 1),
	[codigo] varchar(20) NOT NULL,
	[fecha_pedido] datetime NOT NULL,
	[observacion] varchar(200) NULL,
	[estado] varchar(20) NOT NULL DEFAULT 'Pendiente'
)
GO

CREATE TABLE [Ordensalida]
(
	[OrdensalidaID] int NOT NULL IDENTITY (1, 1),
	[OrdenpedidoID] int NULL,
	[fecha_despacho] datetime NOT NULL,
	[OrdentrabajoID] int NOT NULL,
	[observacion] varchar(200) NULL
)
GO

CREATE TABLE [Ordentrabajo]
(
	[OrdentrabajoID] int NOT NULL IDENTITY (1, 1),
	[EquipoID] int NOT NULL,
	[OrdenpedidoID] int NULL,
	[fecha_programada] date NOT NULL,
	[TipoordentrabajoID] int NOT NULL,
	[fecha_inicio_real] datetime NULL,
	[fecha_fin_real] datetime NULL,
	[horas_hombre] decimal(5,2) NULL,
	[observaciones] varchar(250) NULL,
	[estado] varchar(30) NOT NULL DEFAULT 'Pendiente'
)
GO

CREATE TABLE [Tipoordentrabajo]
(
	[TipoordentrabajoID] int NOT NULL IDENTITY (1, 1),
	[nombre] varchar(50) NOT NULL,
	[descripcion] varchar(150) NULL
)
GO

/* Create Primary Keys, Indexes, Uniques, Checks */

ALTER TABLE [Componente] 
 ADD CONSTRAINT [PK_Componente]
	PRIMARY KEY CLUSTERED ([ComponenteID] ASC)
GO

ALTER TABLE [Componente] 
 ADD CONSTRAINT [UQ_Componente_Codigo] UNIQUE NONCLUSTERED ([codigo] ASC)
GO

ALTER TABLE [Costosot] 
 ADD CONSTRAINT [PK_Costosot]
	PRIMARY KEY CLUSTERED ([CostosotID] ASC)
GO

ALTER TABLE [Costosot] 
 ADD CONSTRAINT [UQ_Costosot_Ordentrabajo] UNIQUE NONCLUSTERED ([OrdentrabajoID] ASC)
GO

ALTER TABLE [Detalleordensalida] 
 ADD CONSTRAINT [PK_Detalleordensalida]
	PRIMARY KEY CLUSTERED ([DetalleordensalidaID] ASC)
GO

ALTER TABLE [Equipo] 
 ADD CONSTRAINT [PK_Equipo]
	PRIMARY KEY CLUSTERED ([EquipoID] ASC)
GO

ALTER TABLE [Equipo] 
 ADD CONSTRAINT [UQ_Equipo_Codigo] UNIQUE NONCLUSTERED ([codigo] ASC)
GO

ALTER TABLE [Ordenpedido] 
 ADD CONSTRAINT [PK_Ordenpedido]
	PRIMARY KEY CLUSTERED ([OrdenpedidoID] ASC)
GO

ALTER TABLE [Ordenpedido] 
 ADD CONSTRAINT [UQ_Ordenpedido_Codigo] UNIQUE NONCLUSTERED ([codigo] ASC)
GO

ALTER TABLE [Ordensalida] 
 ADD CONSTRAINT [PK_Ordensalida]
	PRIMARY KEY CLUSTERED ([OrdensalidaID] ASC)
GO

ALTER TABLE [Ordentrabajo] 
 ADD CONSTRAINT [PK_Ordentrabajo]
	PRIMARY KEY CLUSTERED ([OrdentrabajoID] ASC)
GO

ALTER TABLE [Tipoordentrabajo] 
 ADD CONSTRAINT [PK_Tipoordentrabajo]
	PRIMARY KEY CLUSTERED ([TipoordentrabajoID] ASC)
GO

/* Create Foreign Key Constraints */

ALTER TABLE [Componente] ADD CONSTRAINT [FK_Componente_Equipo]
	FOREIGN KEY ([EquipoID]) REFERENCES [Equipo] ([EquipoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Costosot] ADD CONSTRAINT [FK_Costosot_Ordentrabajo]
	FOREIGN KEY ([OrdentrabajoID]) REFERENCES [Ordentrabajo] ([OrdentrabajoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Detalleordensalida] ADD CONSTRAINT [FK_Detalleordensalida_Componente]
	FOREIGN KEY ([ComponenteID]) REFERENCES [Componente] ([ComponenteID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Detalleordensalida] ADD CONSTRAINT [FK_Detalleordensalida_Ordensalida]
	FOREIGN KEY ([OrdensalidaID]) REFERENCES [Ordensalida] ([OrdensalidaID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Ordensalida] ADD CONSTRAINT [FK_Ordensalida_Ordenpedido]
	FOREIGN KEY ([OrdenpedidoID]) REFERENCES [Ordenpedido] ([OrdenpedidoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Ordensalida] ADD CONSTRAINT [FK_Ordensalida_Ordentrabajo]
	FOREIGN KEY ([OrdentrabajoID]) REFERENCES [Ordentrabajo] ([OrdentrabajoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Ordentrabajo] ADD CONSTRAINT [FK_Ordentrabajo_Equipo]
	FOREIGN KEY ([EquipoID]) REFERENCES [Equipo] ([EquipoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Ordentrabajo] ADD CONSTRAINT [FK_Ordentrabajo_Ordenpedido]
	FOREIGN KEY ([OrdenpedidoID]) REFERENCES [Ordenpedido] ([OrdenpedidoID]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [Ordentrabajo] ADD CONSTRAINT [FK_Ordentrabajo_Tipoordentrabajo]
	FOREIGN KEY ([TipoordentrabajoID]) REFERENCES [Tipoordentrabajo] ([TipoordentrabajoID]) ON DELETE No Action ON UPDATE No Action
GO