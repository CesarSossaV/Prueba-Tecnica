create database productoDB

create table Producto(
	ProductoID int identity(1,1) primary key,
	NombreProducto nvarchar(100) not null,
	Precio decimal ,
	Stock int
)