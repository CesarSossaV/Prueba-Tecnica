-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'InventarioDB')
BEGIN
    CREATE DATABASE InventarioDB;
END
GO

-- Usar la base de datos
USE InventarioDB;
GO

-- Crear la tabla Producto si no existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Producto')
BEGIN
    CREATE TABLE Producto (
        ProductoID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Precio DECIMAL(18,2) NOT NULL,
        Stock INT NOT NULL
    );
    
    PRINT 'Tabla Producto creada exitosamente';
END
ELSE
BEGIN
    PRINT 'Tabla Producto ya existe';
END
GO

-- Insertar datos de prueba
IF NOT EXISTS (SELECT * FROM Producto)
BEGIN
    INSERT INTO Producto (Nombre, Precio, Stock)
    VALUES 
        ('Laptop Gaming', 1500.00, 10),
        ('Mouse Inalámbrico', 25.99, 50),
        ('Teclado Mecánico', 89.99, 30),
        ('Monitor 27"',  299.99, 15),
        ('Auriculares Gamer',  79.99, 25);
    
    PRINT 'Datos de prueba insertados';
END
GO