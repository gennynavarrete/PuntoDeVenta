-- 1. Estructura de datos semilla con modelos reales y precios de mercado (MXN)
CREATE TABLE #TechCatalog (
    NombreBase NVARCHAR(100),
    Marca NVARCHAR(50),
    PrecioBase DECIMAL(10,2),
    Categoria NVARCHAR(20)
);

INSERT INTO #TechCatalog VALUES
('iPhone 15 Pro Max 256GB', 'Apple', 28999, 'Mobile'),
('Galaxy S24 Ultra', 'Samsung', 26499, 'Mobile'),
('MacBook Air M3 13"', 'Apple', 22999, 'Laptop'),
('Laptop Zenbook 14 OLED', 'ASUS', 19500, 'Laptop'),
('ROG Strix G16 Gaming', 'ASUS', 32000, 'Laptop'),
('PlayStation 5 Slim 1TB', 'Sony', 10500, 'Gaming'),
('Xbox Series X', 'Microsoft', 11200, 'Gaming'),
('Nintendo Switch OLED', 'Nintendo', 7200, 'Gaming'),
('Audífonos WH-1000XM5', 'Sony', 6800, 'Audio'),
('AirPods Pro 2da Gen', 'Apple', 4999, 'Audio'),
('Monitor Odyssey G7 32"', 'Samsung', 12500, 'Monitor'),
('Tarjeta Video RTX 4070 Ti', 'NVIDIA', 16800, 'Componente'),
('Procesador Ryzen 9 7900X', 'AMD', 8500, 'Componente'),
('Teclado Mecánico G915', 'Logitech', 4200, 'Periferico'),
('Mouse MX Master 3S', 'Logitech', 1900, 'Periferico'),
('Pantalla OLED C3 55"', 'LG', 24000, 'TV'),
('Smart TV Crystal UHD 65"', 'Samsung', 13500, 'TV'),
('Cámara EOS R6 Mark II', 'Canon', 48000, 'Foto'),
('GoPro HERO12 Black', 'GoPro', 7500, 'Foto'),
('Drone Mavic 3 Pro', 'DJI', 42000, 'Foto'),
('HUAWEI P60 Pro', 'Huawei', 18999, 'Mobile'),
('iPad Pro 12.9" M2', 'Apple', 24500, 'Tablet'),
('Galaxy Tab S9 Ultra', 'Samsung', 21000, 'Tablet');

-- 2. CTE para generar los 230 registros con variaciones únicas
WITH Numerador AS (
    SELECT TOP 250 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS ID
    FROM sys.all_objects a CROSS JOIN sys.all_objects b -- Genera miles de filas para el TOP
),
DataFinal AS (
    SELECT 
        ID,
        -- Cicla los 23 productos base pero añade un sufijo de versión/color para que sean "reales"
        CASE 
            WHEN ID % 3 = 0 THEN c.NombreBase + ' - Space Gray'
            WHEN ID % 3 = 1 THEN c.NombreBase + ' - Silver Edition'
            ELSE c.NombreBase + ' - Midnight Black'
        END AS nombre,
        c.Marca,
        -- Variación de precio para que no sean idénticos (dentro de un rango del 5%)
        CAST(c.PrecioBase * (1 + (CAST(ABS(CHECKSUM(NEWID()) % 10) AS FLOAT) / 100)) AS DECIMAL(10,2)) AS precio,
        -- SKU único basado en marca y correlativo
        UPPER(LEFT(c.Marca, 3)) + '-' + CAST(10000 + ID AS VARCHAR) AS sku,
        -- Stock aleatorio entre 5 y 100
        ABS(CHECKSUM(NEWID()) % 96) + 5 AS stock
    FROM Numerador n
    JOIN #TechCatalog c ON (n.ID % 23) = (SELECT COUNT(*) FROM #TechCatalog c2 WHERE c2.NombreBase < c.NombreBase)
)

-- 3. Inserción final en tu tabla
INSERT INTO productos (nombre, sku, precio, marca, stock)
SELECT nombre, sku, precio, Marca, stock FROM DataFinal;

-- Limpieza
DROP TABLE #TechCatalog;