USE [GestionTiendas];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF NOT EXISTS (SELECT 1 FROM dbo.Clientes)
BEGIN
    BEGIN TRANSACTION;

    DECLARE @ahora datetime2(3) = SYSUTCDATETIME();

    SET IDENTITY_INSERT dbo.Clientes ON;
    INSERT INTO dbo.Clientes (IdCliente, Nombre, Apellidos, Direccion, Correo, ContrasenaHash, Rol, FechaRegistro, Activo) VALUES
    (1, N'Laura', N'Mendoza Ibarra',  N'Calle Ficticia 100, Col. Centro',      N'admin@example.com',   N'AQAAAAIAAYagAAAAEHtw9+4V2CEZtJQe/tLylFn9EOL+Xsf5W2z0roRkEiB8IIbwG52uvD6WhpcnMoJvfA==', 'Administrador', DATEADD(DAY, -120, @ahora), 1),
    (2, N'Diego', N'Rivas Montes',    N'Av. Ejemplo 215, Col. Las Flores',     N'cliente@example.com', N'AQAAAAIAAYagAAAAEI/3/KXeFmlObW+BGG+zhLkQ1KwJKbF/PkpMBzAtuNumsMv+LFlhspELSISAhXnmzA==', 'Cliente',       DATEADD(DAY, -90, @ahora),  1),
    (3, N'Sofía', N'Cárdenas Luna',   N'Privada Muestra 8, Col. Del Valle',    N'sofia@example.com',   N'AQAAAAIAAYagAAAAELUBjdMdl+byZk+nFRY03OotnZH8g8ziWZ822V7440M3byshMa29ywhomrMwUhyYwg==', 'Cliente',       DATEADD(DAY, -45, @ahora),  1),
    (4, N'Marcos', N'Peña Olvera',    N'Calle Prueba 42, Col. San Miguel',     N'marcos@example.com',  N'AQAAAAIAAYagAAAAEAMjyro5OnOSz+dewUrbel5XJmli41Er7JbuklAmuz+AFNEv7ohkXKSywD3bpRx+1Q==', 'Cliente',       DATEADD(DAY, -30, @ahora),  0);
    SET IDENTITY_INSERT dbo.Clientes OFF;

    SET IDENTITY_INSERT dbo.Tiendas ON;
    INSERT INTO dbo.Tiendas (IdTienda, Sucursal, Direccion, FechaRegistro) VALUES
    (1, N'Centro', N'Av. Principal 12, Col. Centro',            DATEADD(DAY, -200, @ahora)),
    (2, N'Norte',  N'Blvd. del Norte 1450, Col. Industrial',    DATEADD(DAY, -180, @ahora)),
    (3, N'Valle',  N'Calle Encino 77, Col. Del Valle',          DATEADD(DAY, -60, @ahora));
    SET IDENTITY_INSERT dbo.Tiendas OFF;

    SET IDENTITY_INSERT dbo.Articulos ON;
    INSERT INTO dbo.Articulos (IdArticulo, Codigo, Descripcion, Precio, ImagenUrl, FechaRegistro) VALUES
    (1,  N'CAF-001', N'Cafetera italiana, 6 tazas',      459.00,  N'/img/articulos/cafetera.svg', DATEADD(DAY, -100, @ahora)),
    (2,  N'TAZ-001', N'Taza de cerámica, 350 ml',        129.00,  N'/img/articulos/taza.svg',     DATEADD(DAY, -100, @ahora)),
    (3,  N'TER-001', N'Termo de acero, 750 ml',          389.00,  N'/img/articulos/termo.svg',    DATEADD(DAY, -100, @ahora)),
    (4,  N'LAM-001', N'Lámpara de escritorio',           649.00,  N'/img/articulos/lampara.svg',  DATEADD(DAY, -95, @ahora)),
    (5,  N'REL-001', N'Reloj de pared, 30 cm',           299.00,  N'/img/articulos/reloj.svg',    DATEADD(DAY, -95, @ahora)),
    (6,  N'MAC-001', N'Maceta de barro con suculenta',   185.50,  N'/img/articulos/maceta.svg',   DATEADD(DAY, -80, @ahora)),
    (7,  N'LIB-001', N'Libreta de puntos A5',            98.00,   N'/img/articulos/libreta.svg',  DATEADD(DAY, -80, @ahora)),
    (8,  N'MOC-001', N'Mochila urbana, 20 L',            899.00,  N'/img/articulos/mochila.svg',  DATEADD(DAY, -70, @ahora)),
    (9,  N'VEL-001', N'Vela de soya, 220 g',             160.00,  N'/img/articulos/vela.svg',     DATEADD(DAY, -70, @ahora)),
    (10, N'TAB-001', N'Tabla de picar de encino',        245.00,  N'/img/articulos/tabla.svg',    DATEADD(DAY, -50, @ahora)),
    (11, N'COJ-001', N'Cojín de lino, 45 x 45 cm',       320.00,  N'/img/articulos/cojin.svg',    DATEADD(DAY, -50, @ahora)),
    (12, N'BOC-001', N'Bocina portátil Bluetooth',       1149.00, N'/img/articulos/bocina.svg',   DATEADD(DAY, -20, @ahora));
    SET IDENTITY_INSERT dbo.Articulos OFF;

    INSERT INTO dbo.TiendaArticulo (IdTienda, IdArticulo, Stock) VALUES
    (1, 1, 14), (1, 2, 60), (1, 3, 22), (1, 4, 6), (1, 5, 11), (1, 7, 85), (1, 9, 30), (1, 11, 0), (1, 12, 3),
    (2, 1, 5),  (2, 2, 35), (2, 3, 0),  (2, 6, 18), (2, 7, 40), (2, 8, 9), (2, 10, 12),
    (3, 2, 20), (3, 4, 2),  (3, 5, 7),  (3, 6, 25), (3, 8, 4), (3, 9, 16), (3, 10, 1), (3, 12, 1);

    SET IDENTITY_INSERT dbo.Compras ON;
    INSERT INTO dbo.Compras (IdCompra, IdCliente, FechaCompra, Total) VALUES
    (1, 2, DATEADD(DAY, -38, @ahora),  715.00),
    (2, 3, DATEADD(DAY, -12, @ahora),  899.00),
    (3, 2, DATEADD(HOUR, -30, @ahora), 1139.00),
    (4, 3, DATEADD(HOUR, -3, @ahora),  474.50);
    SET IDENTITY_INSERT dbo.Compras OFF;

    INSERT INTO dbo.CompraDetalles (IdCompra, IdTienda, IdArticulo, CodigoArticulo, DescripcionArticulo, NombreSucursal, Cantidad, PrecioUnitario) VALUES
    (1, 1, 3, N'TER-001', N'Termo de acero, 750 ml',        N'Centro', 1, 359.00),
    (1, 1, 7, N'LIB-001', N'Libreta de puntos A5',          N'Centro', 1, 98.00),
    (1, 1, 2, N'TAZ-001', N'Taza de cerámica, 350 ml',      N'Centro', 1, 129.00),
    (1, 2, 2, N'TAZ-001', N'Taza de cerámica, 350 ml',      N'Norte',  1, 129.00),
    (2, 2, 8, N'MOC-001', N'Mochila urbana, 20 L',          N'Norte',  1, 899.00),
    (3, 1, 4, N'LAM-001', N'Lámpara de escritorio',         N'Centro', 1, 649.00),
    (3, 1, 7, N'LIB-001', N'Libreta de puntos A5',          N'Centro', 5, 98.00),
    (4, 3, 6, N'MAC-001', N'Maceta de barro con suculenta', N'Valle',  1, 185.50),
    (4, 3, 9, N'VEL-001', N'Vela de soya, 220 g',           N'Valle',  1, 160.00),
    (4, 3, 2, N'TAZ-001', N'Taza de cerámica, 350 ml',      N'Valle',  1, 129.00);

    COMMIT TRANSACTION;
END;
GO
