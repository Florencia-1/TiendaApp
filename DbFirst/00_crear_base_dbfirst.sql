-- ============================================================================
--  00_crear_base_dbfirst.sql
--  Script para crear una base de datos YA EXISTENTE que luego importaremos
--  a C# con el enfoque DB FIRST (scaffolding).
--
--  CÓMO USARLO:
--    1) Abrí SQL Server Management Studio (SSMS) o Azure Data Studio.
--    2) Conectate a TU servidor SQL Server con tu usuario y contraseña.
--    3) Abrí este archivo y ejecutalo (F5).
--    4) Después seguí README_DbFirst.md para generar las clases C#.
-- ============================================================================

-- Crear la base si no existe
IF DB_ID('VentasDb') IS NULL
    CREATE DATABASE VentasDb;
GO

USE VentasDb;
GO

-- Tabla Clientes
IF OBJECT_ID('dbo.Clientes', 'U') IS NULL
CREATE TABLE dbo.Clientes (
    ClienteId   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(150) NULL,
    FechaAlta   DATE NOT NULL DEFAULT GETDATE()
);
GO

-- Tabla Pedidos (con clave foránea a Clientes: relación 1-a-N)
IF OBJECT_ID('dbo.Pedidos', 'U') IS NULL
CREATE TABLE dbo.Pedidos (
    PedidoId    INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId   INT NOT NULL,
    Fecha       DATETIME NOT NULL DEFAULT GETDATE(),
    Total       DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Pedidos_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes(ClienteId)
);
GO

-- Datos de ejemplo
INSERT INTO dbo.Clientes (Nombre, Email) VALUES
    ('Ana Pérez',  'ana@example.com'),
    ('Luis Gómez', 'luis@example.com');
GO

INSERT INTO dbo.Pedidos (ClienteId, Total) VALUES
    (1, 15300.00),
    (1,  4200.50),
    (2,  9990.00);
GO

PRINT 'Base VentasDb creada con datos de ejemplo.';
