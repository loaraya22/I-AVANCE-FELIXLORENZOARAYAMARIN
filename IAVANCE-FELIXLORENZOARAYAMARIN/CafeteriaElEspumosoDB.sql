
IF DB_ID(N'CafeteriaElEspumosoDB') IS NULL
    CREATE DATABASE CafeteriaElEspumosoDB;
GO

USE CafeteriaElEspumosoDB;
GO

-- Se eliminan primero las tablas hijas para respetar las llaves foráneas
IF OBJECT_ID(N'dbo.DetalleVentas', N'U') IS NOT NULL DROP TABLE dbo.DetalleVentas;
IF OBJECT_ID(N'dbo.Ventas',        N'U') IS NOT NULL DROP TABLE dbo.Ventas;
IF OBJECT_ID(N'dbo.Productos',     N'U') IS NOT NULL DROP TABLE dbo.Productos;
IF OBJECT_ID(N'dbo.Clientes',      N'U') IS NOT NULL DROP TABLE dbo.Clientes;
IF OBJECT_ID(N'dbo.Usuarios',      N'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO


CREATE TABLE dbo.Usuarios (
    UsuarioID      INT IDENTITY(1,1) NOT NULL,
    Cedula         NVARCHAR(20)  NOT NULL,
    Nombre         NVARCHAR(50)  NOT NULL,
    Apellidos      NVARCHAR(50)  NOT NULL,
    Telefono       NVARCHAR(15)  NOT NULL,
    Correo         NVARCHAR(80)  NOT NULL,
    NombreUsuario  NVARCHAR(30)  NOT NULL,
    Clave          CHAR(64)      NOT NULL,
    Rol            NVARCHAR(20)  NOT NULL,
    Estado         BIT           NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT (1),
    CONSTRAINT PK_Usuarios PRIMARY KEY (UsuarioID),
    CONSTRAINT UQ_Usuarios_Cedula UNIQUE (Cedula),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN (N'Administrador', N'Cajero'))
);
GO

-- ------------------------------------------------------------
-- Clientes
-- ------------------------------------------------------------
CREATE TABLE dbo.Clientes (
    ClienteID           INT IDENTITY(1,1) NOT NULL,
    Cedula              NVARCHAR(20)  NOT NULL,
    Nombre              NVARCHAR(50)  NOT NULL,
    Apellidos           NVARCHAR(50)  NOT NULL,
    Telefono            NVARCHAR(15)  NOT NULL,
    Correo              NVARCHAR(80)  NOT NULL,
    PorcentajeDescuento DECIMAL(5,2)  NOT NULL CONSTRAINT DF_Clientes_Descuento DEFAULT (0),
    FechaRegistro       DATETIME      NOT NULL CONSTRAINT DF_Clientes_FechaRegistro DEFAULT (GETDATE()),
    CONSTRAINT PK_Clientes PRIMARY KEY (ClienteID),
    CONSTRAINT UQ_Clientes_Cedula UNIQUE (Cedula),
    CONSTRAINT CK_Clientes_Descuento CHECK (PorcentajeDescuento BETWEEN 0 AND 100)
);
GO

-- ------------------------------------------------------------
-- Productos (menú e inventario)
-- Estado = 1 activo, 0 inactivo (baja lógica)
-- ------------------------------------------------------------
CREATE TABLE dbo.Productos (
    ProductoID  INT IDENTITY(1,1) NOT NULL,
    Codigo      NVARCHAR(20)  NOT NULL,
    Nombre      NVARCHAR(80)  NOT NULL,
    Categoria   NVARCHAR(40)  NOT NULL,
    Precio      DECIMAL(10,2) NOT NULL,
    Stock       INT           NOT NULL,
    Estado      BIT           NOT NULL CONSTRAINT DF_Productos_Estado DEFAULT (1),
    CONSTRAINT PK_Productos PRIMARY KEY (ProductoID),
    CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
    CONSTRAINT CK_Productos_Precio CHECK (Precio >= 0),
    CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0)
);
GO

-- ------------------------------------------------------------
-- Ventas (encabezado)
-- ------------------------------------------------------------
CREATE TABLE dbo.Ventas (
    VentaID     INT IDENTITY(1,1) NOT NULL,
    ClienteID   INT           NOT NULL,
    UsuarioID   INT           NOT NULL,
    FechaVenta  DATETIME      NOT NULL CONSTRAINT DF_Ventas_Fecha DEFAULT (GETDATE()),
    Subtotal    DECIMAL(10,2) NOT NULL,
    Descuento   DECIMAL(10,2) NOT NULL,
    Impuesto    DECIMAL(10,2) NOT NULL,
    Total       DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Ventas PRIMARY KEY (VentaID),
    CONSTRAINT FK_Ventas_Clientes FOREIGN KEY (ClienteID) REFERENCES dbo.Clientes (ClienteID),
    CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY (UsuarioID) REFERENCES dbo.Usuarios (UsuarioID),
    CONSTRAINT CK_Ventas_Montos CHECK (Subtotal >= 0 AND Descuento >= 0 AND Impuesto >= 0 AND Total >= 0),
    CONSTRAINT CK_Ventas_Total CHECK (Total = Subtotal - Descuento + Impuesto)
);
GO

-- ------------------------------------------------------------
-- DetalleVentas (líneas de cada venta)
-- ------------------------------------------------------------
CREATE TABLE dbo.DetalleVentas (
    DetalleID      INT IDENTITY(1,1) NOT NULL,
    VentaID        INT           NOT NULL,
    ProductoID     INT           NOT NULL,
    Cantidad       INT           NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    SubtotalLinea  DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_DetalleVentas PRIMARY KEY (DetalleID),
    CONSTRAINT FK_Detalle_Ventas FOREIGN KEY (VentaID) REFERENCES dbo.Ventas (VentaID) ON DELETE CASCADE,
    CONSTRAINT FK_Detalle_Productos FOREIGN KEY (ProductoID) REFERENCES dbo.Productos (ProductoID),
    CONSTRAINT UQ_Detalle_VentaProducto UNIQUE (VentaID, ProductoID),
    CONSTRAINT CK_Detalle_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_Detalle_Precio CHECK (PrecioUnitario >= 0)
);
GO

-- ============================================================
-- DATOS DE PRUEBA
-- Credenciales de prueba:  admin / admin123   y   cajero / cajero123
-- ============================================================

INSERT INTO dbo.Usuarios (Cedula, Nombre, Apellidos, Telefono, Correo, NombreUsuario, Clave, Rol)
VALUES
(N'1-0000-0001', N'Admin',  N'Sistema',   N'22220001', N'admin@espumoso.cr',
    N'admin',  CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2),  N'Administrador'),
(N'1-0000-0002', N'María',  N'Rojas Mora', N'22220002', N'cajero@espumoso.cr',
    N'cajero', CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'cajero123'), 2), N'Cajero');
GO

INSERT INTO dbo.Clientes (Cedula, Nombre, Apellidos, Telefono, Correo, PorcentajeDescuento)
VALUES
(N'0-0000-0000', N'Cliente',  N'General',        N'00000000', N'sin-correo@espumoso.cr',  0),
(N'1-1234-5678', N'Laura',    N'Jiménez Vargas', N'88881234', N'laura.jimenez@correo.com', 10),
(N'2-0456-0789', N'Carlos',   N'Mora Solís',     N'87654321', N'carlos.mora@correo.com',   5),
(N'1-0987-0654', N'Daniela',  N'Rojas Chaves',   N'86001122', N'daniela.rojas@correo.com', 0);
GO

INSERT INTO dbo.Productos (Codigo, Nombre, Categoria, Precio, Stock)
VALUES
(N'CAF-001', N'Café Americano',        N'Bebidas calientes', 1500.00, 100),
(N'CAF-002', N'Capuchino',             N'Bebidas calientes', 2200.00,  80),
(N'CAF-003', N'Latte',                 N'Bebidas calientes', 2400.00,  80),
(N'FRI-001', N'Frappé de café',        N'Bebidas frías',     2800.00,  60),
(N'POS-001', N'Tres leches (porción)', N'Postres',           2300.00,  25),
(N'PAN-001', N'Croissant',             N'Panadería',         1300.00,  40),
(N'PAN-002', N'Empanada de queso',     N'Panadería',         1000.00,  30),
(N'GRA-001', N'Café en grano 250 g',   N'Granos',            4500.00,  50);
GO

-- Dos ventas de ejemplo (impuesto 13 %; descuento = % del cliente sobre el subtotal)
DECLARE @CajeroID         INT = (SELECT UsuarioID FROM dbo.Usuarios WHERE NombreUsuario = N'cajero');
DECLARE @ClienteGeneralID INT = (SELECT ClienteID FROM dbo.Clientes WHERE Cedula = N'0-0000-0000');
DECLARE @ClienteLauraID   INT = (SELECT ClienteID FROM dbo.Clientes WHERE Cedula = N'1-1234-5678');
DECLARE @VentaID INT;

-- Venta 1: 2 Americano + 1 Croissant = 4300 | desc 0 | IVA 559 | total 4859
INSERT INTO dbo.Ventas (ClienteID, UsuarioID, FechaVenta, Subtotal, Descuento, Impuesto, Total)
VALUES (@ClienteGeneralID, @CajeroID, DATEADD(DAY, -1, GETDATE()), 4300.00, 0.00, 559.00, 4859.00);
SET @VentaID = SCOPE_IDENTITY();

INSERT INTO dbo.DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea)
SELECT @VentaID, ProductoID, 2, Precio, Precio * 2 FROM dbo.Productos WHERE Codigo = N'CAF-001';
INSERT INTO dbo.DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea)
SELECT @VentaID, ProductoID, 1, Precio, Precio * 1 FROM dbo.Productos WHERE Codigo = N'PAN-001';

-- Venta 2: 1 Capuchino + 1 Tres leches = 4500 | desc 10 % = 450 | IVA 526.50 | total 4576.50
INSERT INTO dbo.Ventas (ClienteID, UsuarioID, FechaVenta, Subtotal, Descuento, Impuesto, Total)
VALUES (@ClienteLauraID, @CajeroID, GETDATE(), 4500.00, 450.00, 526.50, 4576.50);
SET @VentaID = SCOPE_IDENTITY();

INSERT INTO dbo.DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea)
SELECT @VentaID, ProductoID, 1, Precio, Precio * 1 FROM dbo.Productos WHERE Codigo = N'CAF-002';
INSERT INTO dbo.DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea)
SELECT @VentaID, ProductoID, 1, Precio, Precio * 1 FROM dbo.Productos WHERE Codigo = N'POS-001';

-- El stock refleja lo vendido en las ventas de ejemplo
UPDATE dbo.Productos SET Stock = Stock - 2 WHERE Codigo = N'CAF-001';
UPDATE dbo.Productos SET Stock = Stock - 1 WHERE Codigo IN (N'PAN-001', N'CAF-002', N'POS-001');
GO

-- Verificación rápida
SELECT 'Usuarios' AS Tabla, COUNT(*) AS Registros FROM dbo.Usuarios
UNION ALL SELECT 'Clientes',      COUNT(*) FROM dbo.Clientes
UNION ALL SELECT 'Productos',     COUNT(*) FROM dbo.Productos
UNION ALL SELECT 'Ventas',        COUNT(*) FROM dbo.Ventas
UNION ALL SELECT 'DetalleVentas', COUNT(*) FROM dbo.DetalleVentas;
GO