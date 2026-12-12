USE GestionServiciosDB_Test;
GO

-- Clientes
INSERT INTO Clientes (Nombre, Apellidos, Telefono, Correo, Direccion)
VALUES
('Carlos', 'Ramírez López', '4491234567', 'carlos@test.com', 'Aguascalientes'),
('María', 'González Pérez', '4497654321', 'maria@test.com', 'Aguascalientes');

-- Técnicos
INSERT INTO Tecnicos (Nombre, Apellidos, Telefono, Correo, Especialidad)
VALUES
('José', 'Hernández Ruiz', '4491112233', 'jose@test.com', 'Hardware'),
('Ana', 'Martínez Díaz', '4494445566', 'ana@test.com', 'Software');

-- Equipos
INSERT INTO Equipos (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Descripcion)
VALUES
(1, 'Laptop', 'HP', 'Pavilion 15', 'HP-TEST-001', 'Equipo de prueba'),
(2, 'Laptop', 'Lenovo', 'IdeaPad 3', 'LEN-TEST-002', 'Equipo de prueba');

-- Servicios
INSERT INTO Servicios (Nombre, Descripcion, Precio, DuracionMinutos)
VALUES
('Mantenimiento preventivo', 'Limpieza y revisión general', 500, 60),
('Instalación de sistema', 'Instalación de sistema operativo', 800, 90);

-- Refacciones
INSERT INTO Refacciones (Codigo, Nombre, Descripcion, Precio, Stock)
VALUES
('TEST-001', 'Memoria RAM 8GB', 'Memoria de prueba', 450, 10),
('TEST-002', 'Disco SSD 480GB', 'Unidad de almacenamiento de prueba', 650, 5);
GO