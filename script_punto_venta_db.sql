/* Script para Base de Datos: punto_venta_db
   Compatible con: MSSQL Express 2022
*/

-- 1. Crear la base de datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'punto_venta_db')
BEGIN
    CREATE DATABASE punto_venta_db;
END
GO

USE punto_venta_db;
GO

-- 2. Crear Tabla: productos
CREATE TABLE productos (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    sku VARCHAR(50) UNIQUE,
    precio DECIMAL(10,2) NOT NULL,
    marca VARCHAR(50),
    stock INT NOT NULL
);

-- 3. Crear Tabla: ventas
CREATE TABLE ventas (
    id INT IDENTITY(1,1) PRIMARY KEY,
    folio VARCHAR(20) NOT NULL,
    fecha_venta DATETIME DEFAULT GETDATE(),
    total_productos INT,
    total_ventas DECIMAL(10,2)
);

-- 4. Crear Tabla: detalle_ventas
CREATE TABLE detalle_ventas (
    id INT IDENTITY(1,1) PRIMARY KEY,
    venta_id INT NOT NULL,
    producto_id INT NOT NULL,
    producto VARCHAR(100), -- Nombre del producto al momento de la venta
    precio_unitario DECIMAL(10,2),
    cantidad_producto INT,
    total_detalle DECIMAL(10,2),
    -- Relaciones (Llaves Foráneas)
    CONSTRAINT FK_Venta FOREIGN KEY (venta_id) REFERENCES ventas(id),
    CONSTRAINT FK_Producto FOREIGN KEY (producto_id) REFERENCES productos(id)
);
GO

-- 5. Insertar 20 productos de prueba (Catálogo)
INSERT INTO productos (nombre, sku, precio, marca, stock) VALUES
('Laptop Gamer Pro', 'LPT-001', 15999.00, 'Asus', 10),
('Mouse Inalámbrico', 'MOU-002', 350.50, 'Logitech', 50),
('Teclado Mecánico RGB', 'TEC-003', 1200.00, 'Corsair', 15),
('Monitor 24 Pulgadas', 'MON-004', 2800.00, 'Samsung', 8),
('Auriculares Bluetooth', 'AUD-005', 850.00, 'Sony', 25),
('Impresora Multifuncional', 'IMP-006', 3200.00, 'HP', 5),
('Disco Duro Externo 1TB', 'HDD-007', 1100.00, 'ADATA', 20),
('Memoria USB 64GB', 'USB-008', 150.00, 'Kingston', 100),
('Webcam Full HD', 'CAM-009', 750.00, 'Logitech', 12),
('Silla Ergonómica', 'SIL-010', 4500.00, 'OfficeMax', 6),
('Smartphone 128GB', 'CEL-011', 7200.00, 'Xiaomi', 15),
('Tablet 10 Pulgadas', 'TAB-012', 3800.00, 'Lenovo', 10),
('Cargador Universal', 'CAR-013', 250.00, 'Generico', 40),
('Mochila para Laptop', 'MOC-014', 600.00, 'Targus', 18),
('Hub USB-C', 'HUB-015', 450.00, 'Ugreen', 22),
('Batería Externa', 'POW-016', 550.00, 'Anker', 30),
('Router Wi-Fi 6', 'ROU-017', 1800.00, 'TP-Link', 7),
('Cable HDMI 2.0', 'CAB-018', 120.00, 'Belkin', 60),
('Pad para Mouse', 'PAD-019', 90.00, 'Generico', 80),
('Ventilador para Laptop', 'VEN-020', 400.00, 'CoolerMaster', 14);
GO

-- Consulta rápida para verificar datos
SELECT * FROM productos;