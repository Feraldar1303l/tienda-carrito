USE [GestionTiendas];
GO

IF OBJECT_ID(N'dbo.Clientes') IS NULL
CREATE TABLE dbo.Clientes (
    IdCliente       int             IDENTITY NOT NULL,
    Nombre          nvarchar(100)   NOT NULL,
    Apellidos       nvarchar(150)   NOT NULL,
    Direccion       nvarchar(250)   NOT NULL,
    Correo          nvarchar(254)   NOT NULL,
    ContrasenaHash  nvarchar(256)   NOT NULL,
    Rol             varchar(20)     NOT NULL DEFAULT 'Cliente',
    FechaRegistro   datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    Activo          bit             NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT PK_Clientes PRIMARY KEY (IdCliente)
);
GO

IF OBJECT_ID(N'dbo.Tiendas') IS NULL
CREATE TABLE dbo.Tiendas (
    IdTienda        int             IDENTITY NOT NULL,
    Sucursal        nvarchar(100)   NOT NULL,
    Direccion       nvarchar(250)   NOT NULL,
    FechaRegistro   datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    Activo          bit             NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT PK_Tiendas PRIMARY KEY (IdTienda)
);
GO

IF OBJECT_ID(N'dbo.Articulos') IS NULL
CREATE TABLE dbo.Articulos (
    IdArticulo      int             IDENTITY NOT NULL,
    Codigo          nvarchar(30)    NOT NULL,
    Descripcion     nvarchar(200)   NOT NULL,
    Precio          decimal(12, 2)  NOT NULL,
    ImagenUrl       nvarchar(500)   NULL,
    FechaRegistro   datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    Activo          bit             NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT PK_Articulos PRIMARY KEY (IdArticulo)
);
GO

IF OBJECT_ID(N'dbo.TiendaArticulo') IS NULL
CREATE TABLE dbo.TiendaArticulo (
    IdTienda        int             NOT NULL,
    IdArticulo      int             NOT NULL,
    FechaAsignacion datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    Stock           int             NOT NULL DEFAULT 0,
    CONSTRAINT PK_TiendaArticulo PRIMARY KEY (IdTienda, IdArticulo)
);
GO

IF OBJECT_ID(N'dbo.Carritos') IS NULL
CREATE TABLE dbo.Carritos (
    IdCarrito           int             IDENTITY NOT NULL,
    IdCliente           int             NOT NULL,
    FechaActualizacion  datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    [Version]           rowversion      NOT NULL,
    CONSTRAINT PK_Carritos PRIMARY KEY (IdCarrito)
);
GO

IF OBJECT_ID(N'dbo.CarritoDetalles') IS NULL
CREATE TABLE dbo.CarritoDetalles (
    IdCarritoDetalle    int IDENTITY NOT NULL,
    IdCarrito           int NOT NULL,
    IdTienda            int NOT NULL,
    IdArticulo          int NOT NULL,
    Cantidad            int NOT NULL,
    CONSTRAINT PK_CarritoDetalles PRIMARY KEY (IdCarritoDetalle)
);
GO

IF OBJECT_ID(N'dbo.Compras') IS NULL
CREATE TABLE dbo.Compras (
    IdCompra        int             IDENTITY NOT NULL,
    IdCliente       int             NOT NULL,
    FechaCompra     datetime2(3)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    Total           decimal(18, 2)  NOT NULL,
    CONSTRAINT PK_Compras PRIMARY KEY (IdCompra)
);
GO

IF OBJECT_ID(N'dbo.CompraDetalles') IS NULL
CREATE TABLE dbo.CompraDetalles (
    IdCompraDetalle     int             IDENTITY NOT NULL,
    IdCompra            int             NOT NULL,
    IdTienda            int             NOT NULL,
    IdArticulo          int             NOT NULL,
    CodigoArticulo      nvarchar(30)    NOT NULL,
    DescripcionArticulo nvarchar(200)   NOT NULL,
    NombreSucursal      nvarchar(100)   NOT NULL,
    Cantidad            int             NOT NULL,
    PrecioUnitario      decimal(12, 2)  NOT NULL,
    CONSTRAINT PK_CompraDetalles PRIMARY KEY (IdCompraDetalle)
);
GO
