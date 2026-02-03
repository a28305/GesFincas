-- 1. Crear la base de datos y posicionarse en ella
CREATE DATABASE GesFincasDB;
GO
USE GesFincasDB;
GO

-- 2. TABLAS MAESTRAS (Sin dependencias)
---------------------------------------------------------



CREATE TABLE Users (
    id_user INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(100), -- Usado en User.cs
    email NVARCHAR(100) UNIQUE NOT NULL,
    password NVARCHAR(255) NOT NULL,
    role NVARCHAR(20) DEFAULT 'vecino',
    piso NVARCHAR(50) -- Coincide con el modelo User.cs
);
CREATE TABLE Pisos (
    id_piso INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100), -- Usado en Piso.cs
    puerta NVARCHAR(10),
    bloque NVARCHAR(20),
    direccion NVARCHAR(255)
);

CREATE TABLE Proveedores (
    id_proveedor INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100),
    telefono NVARCHAR(20),
    especialidad NVARCHAR(100),
    calificacion NVARCHAR(50) -- Coincide con Proveedor.cs
);

CREATE TABLE Zonas_Comunes (
    id_zona INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100),
    descripcion NVARCHAR(MAX),
    capacida_max INT -- Coincide con ZonaComun.cs
);

-- 3. TABLAS DE GESTIÓN (Con Claves Foráneas)
---------------------------------------------------------

CREATE TABLE Anuncios (
    id_anuncio INT PRIMARY KEY IDENTITY(1,1),
    titulo NVARCHAR(150),
    contenido NVARCHAR(MAX),
    fechaPublicacion DATETIME DEFAULT GETDATE(),
    prioridad NVARCHAR(50) DEFAULT 'Baja',
    foto_url NVARCHAR(MAX) -- Coincide con Anuncio.cs
);

CREATE TABLE Incidencias (
    id_incidencias INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100), -- Mapeado de Titulo en Incidencias.cs
    Descripcion NVARCHAR(MAX),
    Estado NVARCHAR(50) DEFAULT 'Pendiente',
    Prioridad NVARCHAR(50),
    FechaCreacion DATETIME DEFAULT GETDATE(),
    id_user INT FOREIGN KEY REFERENCES Users(id_user),
    id_proveedor INT FOREIGN KEY REFERENCES Proveedores(id_proveedor)
);

CREATE TABLE Pagos (
    id_pago INT PRIMARY KEY IDENTITY(1,1),
    concepto NVARCHAR(255),
    Cantidad DECIMAL(10,2),
    fechaEmision DATETIME DEFAULT GETDATE(),
    estado NVARCHAR(50) DEFAULT 'Pendiente',
    id_user INT FOREIGN KEY REFERENCES Users(id_user) --
);

CREATE TABLE Reservas (
    id_reserva INT PRIMARY KEY IDENTITY(1,1),
    id_user INT FOREIGN KEY REFERENCES Users(id_user),
    id_zona INT FOREIGN KEY REFERENCES Zonas_Comunes(id_zona),
    fecha_reserva DATE,
    hora_inicio NVARCHAR(10), -- Coincide con Reserva.cs
    hora_fin NVARCHAR(10)
);

CREATE TABLE Documentacion (
    id_documentacion INT PRIMARY KEY IDENTITY(1,1),
    nombre_archivo NVARCHAR(255),
    url_descarga NVARCHAR(MAX),
    tipo NVARCHAR(50), -- Coincide con Documentacion.cs
    id_piso INT FOREIGN KEY REFERENCES Pisos(id_piso)
);

-- 4. TABLAS DE RELACIÓN MUCHOS A MUCHOS (N:M)
---------------------------------------------------------

-- Relación entre Usuarios y Pisos (Un usuario puede tener varios pisos/garajes)
CREATE TABLE UserPiso (
    id_user INT FOREIGN KEY REFERENCES Users(id_user),
    id_piso INT FOREIGN KEY REFERENCES Pisos(id_piso),
    PRIMARY KEY (id_user, id_piso) --
);

-- Relación entre Pisos y Proveedores (Un proveedor atiende a varios pisos)
CREATE TABLE PisoProveedor (
    id_piso INT FOREIGN KEY REFERENCES Pisos(id_piso),
    id_proveedor INT FOREIGN KEY REFERENCES Proveedores(id_proveedor),
    PRIMARY KEY (id_piso, id_proveedor) --
);

USE GesFincasDB;
GO

-- 1. Insertar Pisos de ejemplo
INSERT INTO Pisos (nombre, puerta, bloque, direccion) VALUES 
('Ático A', '4ºA', 'Bloque 1', 'Calle Mayor 12'),
('Bajo B', '0ºB', 'Bloque 1', 'Calle Mayor 12'),
('Primero C', '1ºC', 'Bloque 2', 'Calle Mayor 12');

-- 2. Insertar Usuarios (La contraseña '1234' debería estar encriptada en producción)
INSERT INTO Users (name, email, password, role, piso) VALUES 
('Jaime Admin', 'admin@gesfincas.com', '1234', 'admin', 'Oficina'),
('Juan Vecino', 'juan@correo.com', '1234', 'vecino', '4ºA'),
('Maria Vecina', 'maria@correo.com', '1234', 'vecino', '1ºC');

-- 3. Vincular Usuarios a Pisos (Tabla n:m)
INSERT INTO UserPiso (id_user, id_piso) VALUES 
(2, 1), -- Juan vive en el Ático A
(3, 3); -- Maria vive en el Primero C

-- 4. Insertar Zonas Comunes
INSERT INTO Zonas_Comunes (nombre, descripcion, capacida_max) VALUES 
('Piscina', 'Abierta solo en verano', 30),
('Pista de Pádel', 'Reserva necesaria', 4),
('Gimnasio', 'Abierto 24h', 10);

-- 5. Insertar Proveedores
INSERT INTO Proveedores (nombre, telefono, especialidad, calificacion) VALUES 
('TecnoElevadores', '900123123', 'Ascensores', 'Excelente'),
('Limpiezas Brillantes', '600111222', 'Limpieza', 'Muy buena');

-- 6. Insertar Anuncios de ejemplo
INSERT INTO Anuncios (titulo, contenido, prioridad, foto_url) VALUES 
('Reunión Ordinaria', 'La próxima junta será el lunes a las 20:00h.', 'Urgente', 'https://via.placeholder.com/150'),
('Corte de Agua', 'Corte programado por mantenimiento de 10:00 a 12:00.', 'Media', 'https://via.placeholder.com/150');