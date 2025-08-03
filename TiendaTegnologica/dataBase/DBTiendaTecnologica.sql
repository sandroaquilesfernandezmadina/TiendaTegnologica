CREATE DATABASE TiendaTecnologia;
GO

USE TiendaTecnologia;
GO

CREATE TABLE Categorias (
    idCategoria INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(50) NOT NULL
);
go

CREATE TABLE Productos (
    idProducto INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100) NOT NULL,
    descripcion NVARCHAR(255),
    precio DECIMAL(10,2) NOT NULL,
    stock INT NOT NULL,
    idCategoria INT NOT NULL,
    FOREIGN KEY (idCategoria) REFERENCES Categorias(idCategoria)
);
go

CREATE TABLE tb_pedido (
    npedido varchar(8) primary key,
    fpedido datetime default(getdate()),
    dnicliente varchar(8),
    nomcliente varchar(150),
    emailcliente varchar(255),
    fonocliente varchar(20)
)
go 

CREATE TABLE tb_pedido_detalle (
    npedido varchar(8) references tb_pedido,
    idproducto int references Productos,
    precio decimal(10,2),
    cantidad int
);
go

CREATE OR ALTER PROC usp_productos
AS
SELECT 
    p.idProducto,
    p.nombre,
    p.descripcion,
    p.precio,
    p.stock,
    c.nombre AS nombreCategoria
FROM Productos p
INNER JOIN Categorias c ON p.idCategoria = c.idCategoria;
GO

create or alter proc usp_categorias
as
select * from Categorias;
go


create or alter proc usp_inserta_productos
@nombre varchar(150),
@descripcion varchar(150),
@precio decimal(10,2),
@stock int,
@idCategoria int
as 
insert into Productos
values (@nombre, @descripcion, @precio, @stock, @idCategoria)
go


CREATE OR ALTER PROCEDURE usp_editar_productos
    @idProducto INT,
    @nombre VARCHAR(150),
    @descripcion VARCHAR(150),
    @precio DECIMAL(10,2),
    @stock INT,
    @idCategoria INT
AS
BEGIN
    UPDATE Productos
    SET nombre = @nombre,
        descripcion = @descripcion,
        precio = @precio,
        stock = @stock,
        idCategoria = @idCategoria
    WHERE idProducto = @idProducto
END
GO

CREATE OR ALTER PROC usp_consulta_id_productos
@idProducto INT
AS
BEGIN
SELECT 
    p.nombre,
    p.descripcion,
    p.precio,
    p.stock,
	p.idCategoria,
    c.nombre AS nombreCategoria
FROM Productos p
INNER JOIN Categorias c ON p.idCategoria = c.idCategoria
 WHERE p.idProducto = @idProducto;
 END
 GO 


CREATE OR ALTER PROC usp_eliminar_producto
    @idProducto INT
AS
BEGIN
    DELETE FROM Productos
    WHERE idProducto = @idProducto;
END;
GO


CREATE OR ALTER PROC usp_obtener_categoria_productos
@idcategoria INT
AS
BEGIN
SELECT 
    p.idProducto,          
    p.nombre,
    p.descripcion,
    p.precio,
    p.stock,
	p.idCategoria,
    c.nombre AS nombreCategoria
FROM Productos p
INNER JOIN Categorias c ON p.idCategoria = c.idCategoria
 WHERE p.idCategoria  = @idcategoria;
 END
 GO


 CREATE OR ALTER FUNCTION dbo.fx_autogenera()
RETURNS VARCHAR(8)
AS
BEGIN
    DECLARE @n INT;
    DECLARE @aux VARCHAR(8) = (SELECT TOP 1 npedido FROM tb_pedido ORDER BY npedido DESC);

    IF (@aux IS NULL)
        SET @n = 1;
    ELSE
        SET @n = CAST(@aux AS INT) + 1;

    RETURN REPLICATE('0', 8 - LEN(CAST(@n AS VARCHAR(8)))) + CAST(@n AS VARCHAR(8));
END;
GO

CREATE OR ALTER PROCEDURE usp_pedido_add
    @npedido VARCHAR(8) OUTPUT,
    @dnicliente VARCHAR(8),
    @nomcliente VARCHAR(150),
    @emailcliente VARCHAR(255),
    @fonocliente VARCHAR(20)
AS 
BEGIN
    SET @npedido = dbo.fx_autogenera();

    INSERT INTO tb_pedido (npedido, dnicliente, nomcliente, emailcliente, fonocliente)
    VALUES (@npedido, @dnicliente, @nomcliente, @emailcliente, @fonocliente);
END;
GO


CREATE OR ALTER PROCEDURE usp_pedido_detalle_add
    @npedido VARCHAR(8),
    @idproducto INT,
    @pre DECIMAL(10,2),
    @cantidad INT
AS
BEGIN
    INSERT INTO tb_pedido_detalle (npedido, idproducto, precio, cantidad)
    VALUES (@npedido, @idproducto, @pre, @cantidad);
END;
GO


INSERT INTO Categorias(nombre) VALUES 
('Celulares'),
('Laptops'),
('Audios'),
('Audífonos'),
('PCs');



-- Insertar 6 productos por cada categoría
-- Categoría 1: Celulares
INSERT INTO Productos(nombre, descripcion, precio, stock, idCategoria) VALUES
('iPhone 13', 'Smartphone de última generación', 999.99, 50, 1),
('Samsung Galaxy S23', 'Smartphone de alta gama', 899.99, 40, 1),
('Xiaomi Redmi Note 12', 'Smartphone económico', 299.99, 70, 1),
('Google Pixel 7', 'Smartphone con cámara avanzada', 799.99, 35, 1),
('Motorola Edge 30', 'Smartphone con pantalla OLED', 649.99, 25, 1),
('OnePlus 10 Pro', 'Smartphone potente y rápido', 749.99, 30, 1);

-- Categoría 2: Laptops
INSERT INTO Productos(nombre, descripcion, precio, stock, idCategoria) VALUES
('Dell XPS 13', 'Ultrabook con pantalla infinita', 1299.99, 20, 2),
('MacBook Air M2', 'Laptop liviana con chip Apple', 1199.99, 15, 2),
('Lenovo ThinkPad X1', 'Laptop empresarial robusta', 1399.99, 10, 2),
('HP Spectre x360', 'Laptop convertible premium', 1299.99, 12, 2),
('ASUS ZenBook 14', 'Laptop delgada y elegante', 999.99, 18, 2),
('Acer Swift 3', 'Laptop asequible para estudiantes', 699.99, 25, 2);

-- Categoría 3: Audios
INSERT INTO Productos(nombre, descripcion, precio, stock, idCategoria) VALUES
('Bose SoundLink', 'Altavoz Bluetooth portátil', 199.99, 40, 3),
('JBL Charge 5', 'Altavoz resistente al agua', 179.99, 35, 3),
('Sony SRS-XB43', 'Altavoz con graves profundos', 229.99, 30, 3);


-- Categoría 4: Audífonos
INSERT INTO Productos(nombre, descripcion, precio, stock, idCategoria) VALUES
('Sony WH-1000XM5', 'Audífonos con cancelación de ruido', 399.99, 20, 4),
('Apple AirPods Pro', 'Auriculares inalámbricos premium', 249.99, 35, 4),
('Bose QuietComfort 45', 'Audífonos para viajes', 349.99, 15, 4);


-- Categoría 5: PCs
INSERT INTO Productos(nombre, descripcion, precio, stock, idCategoria) VALUES
('Alienware Aurora R13', 'PC gamer de alto rendimiento', 2499.99, 10, 5),
('HP Omen 30L', 'PC para gaming y multimedia', 1999.99, 12, 5),
('Lenovo Legion T5', 'PC con procesador Ryzen', 1799.99, 15, 5);



