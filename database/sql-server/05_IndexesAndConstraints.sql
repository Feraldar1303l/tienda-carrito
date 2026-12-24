USE [GestionTiendas];
GO

IF OBJECT_ID(N'dbo.CK_Clientes_Rol') IS NULL
    ALTER TABLE dbo.Clientes ADD CONSTRAINT CK_Clientes_Rol CHECK (Rol IN ('Cliente', 'Administrador'));
IF OBJECT_ID(N'dbo.CK_Articulos_Precio') IS NULL
    ALTER TABLE dbo.Articulos ADD CONSTRAINT CK_Articulos_Precio CHECK (Precio > 0);
IF OBJECT_ID(N'dbo.CK_TiendaArticulo_Stock') IS NULL
    ALTER TABLE dbo.TiendaArticulo ADD CONSTRAINT CK_TiendaArticulo_Stock CHECK (Stock >= 0);
IF OBJECT_ID(N'dbo.CK_CarritoDetalles_Cantidad') IS NULL
    ALTER TABLE dbo.CarritoDetalles ADD CONSTRAINT CK_CarritoDetalles_Cantidad CHECK (Cantidad > 0);
IF OBJECT_ID(N'dbo.CK_Compras_Total') IS NULL
    ALTER TABLE dbo.Compras ADD CONSTRAINT CK_Compras_Total CHECK (Total >= 0);
IF OBJECT_ID(N'dbo.CK_CompraDetalles_Cantidad') IS NULL
    ALTER TABLE dbo.CompraDetalles ADD CONSTRAINT CK_CompraDetalles_Cantidad CHECK (Cantidad > 0);
IF OBJECT_ID(N'dbo.CK_CompraDetalles_PrecioUnitario') IS NULL
    ALTER TABLE dbo.CompraDetalles ADD CONSTRAINT CK_CompraDetalles_PrecioUnitario CHECK (PrecioUnitario > 0);
GO

IF INDEXPROPERTY(OBJECT_ID(N'dbo.Clientes'), N'UX_Clientes_Correo', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UX_Clientes_Correo ON dbo.Clientes (Correo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.Tiendas'), N'UX_Tiendas_Sucursal', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UX_Tiendas_Sucursal ON dbo.Tiendas (Sucursal);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.Articulos'), N'UX_Articulos_Codigo', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UX_Articulos_Codigo ON dbo.Articulos (Codigo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.Carritos'), N'UX_Carritos_IdCliente', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UX_Carritos_IdCliente ON dbo.Carritos (IdCliente);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CarritoDetalles'), N'UX_CarritoDetalles_Articulo', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UX_CarritoDetalles_Articulo ON dbo.CarritoDetalles (IdCarrito, IdTienda, IdArticulo);
GO

IF INDEXPROPERTY(OBJECT_ID(N'dbo.TiendaArticulo'), N'IX_TiendaArticulo_IdArticulo', 'IndexID') IS NULL
    CREATE INDEX IX_TiendaArticulo_IdArticulo ON dbo.TiendaArticulo (IdArticulo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CarritoDetalles'), N'IX_CarritoDetalles_TiendaArticulo', 'IndexID') IS NULL
    CREATE INDEX IX_CarritoDetalles_TiendaArticulo ON dbo.CarritoDetalles (IdTienda, IdArticulo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.Compras'), N'IX_Compras_IdCliente_FechaCompra', 'IndexID') IS NULL
    CREATE INDEX IX_Compras_IdCliente_FechaCompra ON dbo.Compras (IdCliente, FechaCompra);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.Compras'), N'IX_Compras_FechaCompra', 'IndexID') IS NULL
    CREATE INDEX IX_Compras_FechaCompra ON dbo.Compras (FechaCompra);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CompraDetalles'), N'IX_CompraDetalles_IdCompra', 'IndexID') IS NULL
    CREATE INDEX IX_CompraDetalles_IdCompra ON dbo.CompraDetalles (IdCompra);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CompraDetalles'), N'IX_CompraDetalles_IdTienda', 'IndexID') IS NULL
    CREATE INDEX IX_CompraDetalles_IdTienda ON dbo.CompraDetalles (IdTienda);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CompraDetalles'), N'IX_CompraDetalles_IdArticulo', 'IndexID') IS NULL
    CREATE INDEX IX_CompraDetalles_IdArticulo ON dbo.CompraDetalles (IdArticulo);
GO

IF OBJECT_ID(N'dbo.__EFMigrationsHistory') IS NULL
CREATE TABLE dbo.__EFMigrationsHistory (
    MigrationId     nvarchar(150)   NOT NULL,
    ProductVersion  nvarchar(32)    NOT NULL,
    CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261224040649_EsquemaInicial')
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20261224040649_EsquemaInicial', N'8.0.34');
GO
