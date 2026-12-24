USE [GestionTiendas];
GO

IF OBJECT_ID(N'dbo.FK_TiendaArticulo_Tiendas') IS NULL
    ALTER TABLE dbo.TiendaArticulo ADD CONSTRAINT FK_TiendaArticulo_Tiendas
        FOREIGN KEY (IdTienda) REFERENCES dbo.Tiendas (IdTienda);
GO

IF OBJECT_ID(N'dbo.FK_TiendaArticulo_Articulos') IS NULL
    ALTER TABLE dbo.TiendaArticulo ADD CONSTRAINT FK_TiendaArticulo_Articulos
        FOREIGN KEY (IdArticulo) REFERENCES dbo.Articulos (IdArticulo);
GO

IF OBJECT_ID(N'dbo.FK_Carritos_Clientes') IS NULL
    ALTER TABLE dbo.Carritos ADD CONSTRAINT FK_Carritos_Clientes
        FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes (IdCliente);
GO

IF OBJECT_ID(N'dbo.FK_CarritoDetalles_Carritos') IS NULL
    ALTER TABLE dbo.CarritoDetalles ADD CONSTRAINT FK_CarritoDetalles_Carritos
        FOREIGN KEY (IdCarrito) REFERENCES dbo.Carritos (IdCarrito) ON DELETE CASCADE;
GO

IF OBJECT_ID(N'dbo.FK_CarritoDetalles_TiendaArticulo') IS NULL
    ALTER TABLE dbo.CarritoDetalles ADD CONSTRAINT FK_CarritoDetalles_TiendaArticulo
        FOREIGN KEY (IdTienda, IdArticulo) REFERENCES dbo.TiendaArticulo (IdTienda, IdArticulo) ON DELETE CASCADE;
GO

IF OBJECT_ID(N'dbo.FK_Compras_Clientes') IS NULL
    ALTER TABLE dbo.Compras ADD CONSTRAINT FK_Compras_Clientes
        FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes (IdCliente);
GO

IF OBJECT_ID(N'dbo.FK_CompraDetalles_Compras') IS NULL
    ALTER TABLE dbo.CompraDetalles ADD CONSTRAINT FK_CompraDetalles_Compras
        FOREIGN KEY (IdCompra) REFERENCES dbo.Compras (IdCompra) ON DELETE CASCADE;
GO

IF OBJECT_ID(N'dbo.FK_CompraDetalles_Tiendas') IS NULL
    ALTER TABLE dbo.CompraDetalles ADD CONSTRAINT FK_CompraDetalles_Tiendas
        FOREIGN KEY (IdTienda) REFERENCES dbo.Tiendas (IdTienda);
GO

IF OBJECT_ID(N'dbo.FK_CompraDetalles_Articulos') IS NULL
    ALTER TABLE dbo.CompraDetalles ADD CONSTRAINT FK_CompraDetalles_Articulos
        FOREIGN KEY (IdArticulo) REFERENCES dbo.Articulos (IdArticulo);
GO
