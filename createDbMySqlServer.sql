-- ============================================================
--  GesFincas — Script completo de base de datos
--  SQL Server Express
--  Incluye: CREATE DATABASE, CREATE TABLES, INSERT datos demo
-- ============================================================

USE master;
GO

-- Eliminar la BD si ya existe (para reinstalación limpia)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'GesFincasDB')
BEGIN
    ALTER DATABASE GesFincasDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GesFincasDB;
END
GO

CREATE DATABASE GesFincasDB;
GO

USE GesFincasDB;
GO

-- ============================================================
--  1. TABLAS MAESTRAS (sin dependencias externas)
-- ============================================================

CREATE TABLE Users (
    id_user     INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100)  NOT NULL,
    Email       NVARCHAR(150)  NOT NULL UNIQUE,
    Password    NVARCHAR(255)  NOT NULL,
    Role        NVARCHAR(20)   NOT NULL DEFAULT 'vecino'
        CONSTRAINT CK_Users_Role CHECK (Role IN ('admin', 'vecino', 'presidente'))
);
GO

CREATE TABLE Pisos (
    id_piso     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100)  NOT NULL,
    Direccion   NVARCHAR(255)  NOT NULL
);
GO

CREATE TABLE Proveedores (
    id_proveedor    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(100)  NOT NULL,
    Telefono        NVARCHAR(20)   NOT NULL,
    Especialidad    NVARCHAR(100)  NOT NULL,
    Calificacion    DECIMAL(3,2)   NULL DEFAULT 0,
    TotalVotos      INT            NOT NULL DEFAULT 0
);
GO

-- ============================================================
--  2. TABLAS CON DEPENDENCIA DE Pisos
-- ============================================================

CREATE TABLE Zonas_Comunes (
    id_zona         INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(100)  NOT NULL,
    Descripcion     NVARCHAR(500)  NULL,
    Capacida_max    INT            NOT NULL DEFAULT 10,
    Foto_url        NVARCHAR(500)  NULL,
    id_piso         INT            NULL
        CONSTRAINT FK_ZonasComunes_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE SET NULL
);
GO

CREATE TABLE Anuncios (
    id_anuncio          INT IDENTITY(1,1) PRIMARY KEY,
    Titulo              NVARCHAR(150)  NOT NULL,
    Contenido           NVARCHAR(2000) NOT NULL,
    FechaPublicacion    DATETIME       NOT NULL DEFAULT GETDATE(),
    Prioridad           NVARCHAR(20)   NOT NULL DEFAULT 'Baja'
        CONSTRAINT CK_Anuncios_Prioridad CHECK (Prioridad IN ('Baja', 'Media', 'Alta')),
    Foto_url            NVARCHAR(500)  NULL,
    id_piso             INT            NULL
        CONSTRAINT FK_Anuncios_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE SET NULL
);
GO

CREATE TABLE Documentacion (
    id_documentacion    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_archivo      NVARCHAR(200)  NOT NULL,
    Tipo                NVARCHAR(50)   NULL,
    Descripcion         NVARCHAR(500)  NULL,
    Url_descarga        NVARCHAR(500)  NOT NULL,
    Fecha_subida        DATETIME       NULL DEFAULT GETDATE(),
    id_piso             INT            NULL
        CONSTRAINT FK_Documentacion_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE SET NULL
);
GO

-- ============================================================
--  3. TABLAS CON DEPENDENCIA DE Users + Pisos
-- ============================================================

CREATE TABLE Incidencias (
    id_incidencias  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(150)  NOT NULL,   -- Nota: la propiedad del modelo se llama "Titulo"
    Descripcion     NVARCHAR(2000) NOT NULL,
    Estado          NVARCHAR(30)   NOT NULL DEFAULT 'Nueva'
        CONSTRAINT CK_Incidencias_Estado CHECK (Estado IN ('Nueva','Asignada','En Proceso','Resuelta','Cerrada')),
    Prioridad       NVARCHAR(20)   NOT NULL DEFAULT 'Media'
        CONSTRAINT CK_Incidencias_Prioridad CHECK (Prioridad IN ('Baja','Media','Alta')),
    Foto_URL        NVARCHAR(500)  NULL,
    FechaCreacion   DATETIME       NOT NULL DEFAULT GETDATE(),
    id_user         INT            NOT NULL
        CONSTRAINT FK_Incidencias_User FOREIGN KEY REFERENCES Users(id_user),
    id_proveedor    INT            NULL
        CONSTRAINT FK_Incidencias_Proveedor FOREIGN KEY REFERENCES Proveedores(id_proveedor)
        ON DELETE SET NULL,
    id_piso         INT            NULL
        CONSTRAINT FK_Incidencias_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE SET NULL
);
GO

CREATE TABLE Pagos (
    id_pago             INT IDENTITY(1,1) PRIMARY KEY,
    Concepto            NVARCHAR(200)  NOT NULL,
    Cantidad            DECIMAL(10,2)  NOT NULL,
    FechaEmision        DATETIME       NOT NULL DEFAULT GETDATE(),
    FechaVencimiento    DATETIME       NULL,
    FechaPago           DATETIME       NULL,
    Estado              NVARCHAR(20)   NOT NULL DEFAULT 'Pendiente'
        CONSTRAINT CK_Pagos_Estado CHECK (Estado IN ('Pendiente','Pagado','Vencido')),
    id_user             INT            NOT NULL
        CONSTRAINT FK_Pagos_User FOREIGN KEY REFERENCES Users(id_user),
    id_piso             INT            NULL
        CONSTRAINT FK_Pagos_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE SET NULL
);
GO

CREATE TABLE Mensajes (
    id_mensaje      INT IDENTITY(1,1) PRIMARY KEY,
    Contenido       NVARCHAR(1000) NOT NULL,
    Fecha_envio     DATETIME       NOT NULL DEFAULT GETDATE(),
    id_user         INT            NOT NULL
        CONSTRAINT FK_Mensajes_User FOREIGN KEY REFERENCES Users(id_user),
    id_piso         INT            NOT NULL
        CONSTRAINT FK_Mensajes_Piso FOREIGN KEY REFERENCES Pisos(id_piso),
    Nombre_usuario  NVARCHAR(100)  NULL
);
GO

-- ============================================================
--  4. TABLAS CON DEPENDENCIA DE Zonas_Comunes
-- ============================================================

CREATE TABLE Reservas (
    id_reserva      INT IDENTITY(1,1) PRIMARY KEY,
    id_user         INT            NOT NULL
        CONSTRAINT FK_Reservas_User FOREIGN KEY REFERENCES Users(id_user),
    id_zona         INT            NOT NULL
        CONSTRAINT FK_Reservas_Zona FOREIGN KEY REFERENCES Zonas_Comunes(id_zona)
        ON DELETE CASCADE,
    Fecha_reserva   DATE           NOT NULL,
    Hora_inicio     TIME           NOT NULL,
    Hora_fin        TIME           NOT NULL
);
GO

-- ============================================================
--  5. TABLAS N:M (relaciones muchos a muchos)
-- ============================================================

CREATE TABLE UserPiso (
    id_user     INT            NOT NULL
        CONSTRAINT FK_UserPiso_User FOREIGN KEY REFERENCES Users(id_user)
        ON DELETE CASCADE,
    id_piso     INT            NOT NULL
        CONSTRAINT FK_UserPiso_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE CASCADE,
    Puerta      NVARCHAR(10)   NULL,
    Bloque      NVARCHAR(10)   NULL,
    CONSTRAINT PK_UserPiso PRIMARY KEY (id_user, id_piso)
);
GO

CREATE TABLE PisoProveedor (
    id_piso         INT            NOT NULL
        CONSTRAINT FK_PisoProveedor_Piso FOREIGN KEY REFERENCES Pisos(id_piso)
        ON DELETE CASCADE,
    id_proveedor    INT            NOT NULL
        CONSTRAINT FK_PisoProveedor_Proveedor FOREIGN KEY REFERENCES Proveedores(id_proveedor)
        ON DELETE CASCADE,
    CONSTRAINT PK_PisoProveedor PRIMARY KEY (id_piso, id_proveedor)
);
GO

CREATE TABLE ValoracionesProveedores (
    id_valoracion   INT IDENTITY(1,1) PRIMARY KEY,
    id_proveedor    INT            NOT NULL
        CONSTRAINT FK_Val_Proveedor FOREIGN KEY REFERENCES Proveedores(id_proveedor)
        ON DELETE CASCADE,
    id_user         INT            NOT NULL
        CONSTRAINT FK_Val_User FOREIGN KEY REFERENCES Users(id_user),
    Puntuacion      INT            NOT NULL
        CONSTRAINT CK_Val_Puntuacion CHECK (Puntuacion BETWEEN 1 AND 5),
    Fecha           DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Val_ProveedorUser UNIQUE (id_proveedor, id_user)
);
GO

-- ============================================================
--  6. ÍNDICES para mejorar rendimiento de queries frecuentes
-- ============================================================

CREATE INDEX IX_Incidencias_IdPiso    ON Incidencias(id_piso);
CREATE INDEX IX_Incidencias_IdUser    ON Incidencias(id_user);
CREATE INDEX IX_Incidencias_Estado    ON Incidencias(Estado);
CREATE INDEX IX_Pagos_IdUser          ON Pagos(id_user);
CREATE INDEX IX_Pagos_IdPiso          ON Pagos(id_piso);
CREATE INDEX IX_Pagos_Estado          ON Pagos(Estado);
CREATE INDEX IX_Mensajes_IdPiso       ON Mensajes(id_piso);
CREATE INDEX IX_Reservas_IdZona       ON Reservas(id_zona);
CREATE INDEX IX_Reservas_Fecha        ON Reservas(Fecha_reserva);
CREATE INDEX IX_Users_Email           ON Users(Email);
GO

-- ============================================================
--  7. STORED PROCEDURE: Recalcular media de proveedor
--     (usado tras ValorarProveedor en el repositorio)
-- ============================================================

CREATE OR ALTER PROCEDURE sp_RecalcularCalificacion
    @id_proveedor INT
AS
BEGIN
    UPDATE Proveedores
    SET Calificacion = (
        SELECT AVG(CAST(Puntuacion AS DECIMAL(3,2)))
        FROM ValoracionesProveedores
        WHERE id_proveedor = @id_proveedor
    ),
    TotalVotos = (
        SELECT COUNT(*) FROM ValoracionesProveedores
        WHERE id_proveedor = @id_proveedor
    )
    WHERE id_proveedor = @id_proveedor;
END;
GO

-- ============================================================
--  8. INSERT — DATOS DE DEMOSTRACIÓN
-- ============================================================

-- ── USUARIOS ─────────────────────────────────────────────────
-- Contraseñas en texto plano (como está la app actualmente)
-- En producción deberían ser hashes bcrypt

INSERT INTO Users (Name, Email, Password, Role) VALUES
('Admin Jaime',     'admin@gesfincas.com',      'admin123',    'admin'),
('Admin Asier',     'asier@gesfincas.com',       'admin123',    'admin'),
('María García',    'maria@vecinos.com',          'vecino123',   'vecino'),
('Carlos López',    'carlos@vecinos.com',         'vecino123',   'vecino'),
('Ana Martínez',    'ana@vecinos.com',            'vecino123',   'vecino'),
('Pedro Sánchez',   'pedro@vecinos.com',          'vecino123',   'vecino'),
('Laura Fernández', 'laura@vecinos.com',          'vecino123',   'vecino'),
('Jorge Ruiz',      'jorge@vecinos.com',          'vecino123',   'vecino'),
('Carmen Torres',   'carmen@vecinos.com',         'vecino123',   'vecino'),
('Miguel Navarro',  'miguel@vecinos.com',         'vecino123',   'presidente'),
('Sofía Molina',    'sofia@vecinos.com',          'vecino123',   'vecino'),
('Roberto Gil',     'roberto@vecinos.com',        'vecino123',   'vecino');
GO

-- ── PISOS / COMUNIDADES ──────────────────────────────────────

INSERT INTO Pisos (Nombre, Direccion) VALUES
('Comunidad Bajo B',        'Calle Mayor 12, Zaragoza'),
('Residencial Las Palmas',  'Avenida Goya 45, Zaragoza'),
('Edificio Paseo Ibón',     'Paseo Ibón 8, Zaragoza'),
('Urbanización El Pinar',   'Calle Pinar 23, Zaragoza'),
('Comunidad Delicias',      'Calle Delicias 67, Zaragoza'),
('Torre Miralbueno',        'Avenida Ranillas 15, Zaragoza');
GO

-- ── RELACIONES USER-PISO (N:M) ───────────────────────────────
-- Admin gestiona todas las comunidades
INSERT INTO UserPiso (id_user, id_piso, Bloque, Puerta) VALUES
(1, 1, 'A', '1'),
(1, 2, NULL, NULL),
(1, 3, NULL, NULL),
(1, 4, NULL, NULL),
(1, 5, NULL, NULL),
(1, 6, NULL, NULL),
(2, 1, NULL, NULL),
(2, 2, NULL, NULL);
GO

-- Vecinos asignados a Bajo B (piso 1)
INSERT INTO UserPiso (id_user, id_piso, Bloque, Puerta) VALUES
(3,  1, 'A', '1A'),
(4,  1, 'A', '1B'),
(5,  1, 'B', '2A'),
(6,  1, 'B', '2B'),
(10, 1, 'A', '3A');  -- Miguel es presidente de Bajo B
GO

-- Vecinos asignados a Las Palmas (piso 2)
INSERT INTO UserPiso (id_user, id_piso, Bloque, Puerta) VALUES
(7,  2, 'C', '1A'),
(8,  2, 'C', '1B'),
(9,  2, 'D', '2A'),
(11, 2, 'D', '2B'),
(12, 2, 'E', '3A');
GO

-- ── PROVEEDORES ──────────────────────────────────────────────

INSERT INTO Proveedores (Nombre, Telefono, Especialidad, Calificacion, TotalVotos) VALUES
('TecnoElevadores S.L.',    '976 111 222',  'Ascensores y elevadores',      4.20, 5),
('Limpiezas Brillantes',    '976 333 444',  'Limpieza y mantenimiento',      3.80, 4),
('FontaZar Fontanería',     '976 555 666',  'Fontanería y saneamiento',      4.60, 3),
('ElectroComunidad',        '976 777 888',  'Electricidad e instalaciones',  4.00, 2),
('PinturasPro Zaragoza',    '976 999 000',  'Pintura y revestimientos',      4.80, 5),
('Cerrajería 24h',          '976 121 212',  'Cerrajería y seguridad',        4.40, 3),
('JardineríaVerde',         '976 343 434',  'Jardinería y zonas verdes',     3.60, 2);
GO

-- ── RELACIONES PISO-PROVEEDOR ─────────────────────────────────

INSERT INTO PisoProveedor (id_piso, id_proveedor) VALUES
(1, 1), (1, 2), (1, 3), (1, 4),
(2, 1), (2, 2), (2, 5),
(3, 3), (3, 4), (3, 6),
(4, 2), (4, 5), (4, 7),
(5, 1), (5, 3), (5, 6),
(6, 2), (6, 4), (6, 7);
GO

-- ── ZONAS COMUNES ────────────────────────────────────────────

INSERT INTO Zonas_Comunes (Nombre, Descripcion, Capacida_max, Foto_url, id_piso) VALUES
('Piscina Comunitaria',    'Piscina exterior con acceso en verano (junio-septiembre)',                         30, 'https://images.unsplash.com/photo-1575429198097-0414ec08e8cd?w=600&h=400&fit=crop', 1),
('Sala de Reuniones',      'Sala equipada con proyector y capacidad para 20 personas',                        20, 'https://images.unsplash.com/photo-1582192730841-2a682d7375f9?w=600&h=400&fit=crop', 1),
('Pista de Pádel',         'Pista de pádel exterior con iluminación nocturna',                                 4, 'https://images.unsplash.com/photo-1554068865-24cecd4e34b8?w=600&h=400&fit=crop', 1),
('Gimnasio',               'Gimnasio equipado con máquinas cardio y de musculación',                          15, 'https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=600&h=400&fit=crop', 1),
('Jardín Comunitario',     'Zona verde con barbacoa y área infantil',                                         50, 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&h=400&fit=crop', 2),
('Sala Polivalente',       'Sala para eventos, celebraciones y actividades comunitarias',                     40, 'https://images.unsplash.com/photo-1604328698692-f76ea9498e76?w=600&h=400&fit=crop', 2),
('Piscina Cubierta',       'Piscina climatizada con acceso todo el año',                                      20, 'https://images.unsplash.com/photo-1571902943202-507ec2618e8f?w=600&h=400&fit=crop', 3);
GO

-- ── ANUNCIOS ─────────────────────────────────────────────────

INSERT INTO Anuncios (Titulo, Contenido, FechaPublicacion, Prioridad, id_piso) VALUES
('Corte de agua el viernes',
 'Se informa a todos los vecinos que el viernes 14 de marzo habrá un corte de suministro de agua entre las 9:00 y las 14:00 horas por trabajos de mantenimiento en la red.',
 DATEADD(day, -3, GETDATE()), 'Alta', 1),

('Reunión de comunidad — 20 de marzo',
 'Se convoca a todos los propietarios a la reunión ordinaria de comunidad el próximo 20 de marzo a las 19:00h en la Sala de Reuniones. Orden del día: aprobación de presupuesto anual y obras en el portal.',
 DATEADD(day, -7, GETDATE()), 'Media', 1),

('Nuevas normas de uso de la piscina',
 'A partir del 1 de junio entran en vigor las nuevas normas de uso de la piscina. Horario: 10:00 - 22:00h. Uso de gorro obligatorio. Máximo 30 personas simultáneas.',
 DATEADD(day, -14, GETDATE()), 'Baja', 1),

('Obras en el portal — semana del 17',
 'Durante la semana del 17 al 21 de marzo se realizarán obras de pintura y reparación en el portal principal. Disculpen las molestias.',
 DATEADD(day, -2, GETDATE()), 'Media', 2),

('Aviso: no aparcar en zona de carga',
 'Se recuerda a todos los vecinos que la zona de carga y descarga es de uso exclusivo para mudanzas y proveedores. Se procederá a retirar los vehículos infractores.',
 DATEADD(day, -10, GETDATE()), 'Alta', 2);
GO

-- ── INCIDENCIAS ──────────────────────────────────────────────
-- Nota: la columna se llama "Nombre" en BD pero "Titulo" en el modelo C#

INSERT INTO Incidencias (Nombre, Descripcion, Estado, Prioridad, FechaCreacion, id_user, id_piso) VALUES
('Ascensor averiado',
 'El ascensor del bloque A lleva dos días sin funcionar. Apt: 1A | Ubicación: Bloque A',
 'En Proceso', 'Alta', DATEADD(day, -2, GETDATE()), 3, 1),

('Fuga de agua en garaje',
 'Hay una fuga de agua visible en el techo del garaje, nivel -1, plaza 23. Apt: 1B | Ubicación: Garaje',
 'Nueva', 'Alta', DATEADD(day, -1, GETDATE()), 4, 1),

('Bombilla fundida en escalera',
 'La bombilla del tercer rellano del bloque B lleva una semana fundida. Apt: 2A | Ubicación: Escalera Bloque B',
 'Resuelta', 'Baja', DATEADD(day, -10, GETDATE()), 5, 1),

('Puerta del portal no cierra bien',
 'La puerta principal del portal no cierra correctamente, queda entreabierta. Apt: 2B | Ubicación: Portal principal',
 'Asignada', 'Media', DATEADD(day, -5, GETDATE()), 6, 1),

('Ruido excesivo en piscina',
 'Varios vecinos se quejan del ruido generado en la zona de piscina después de las 22:00h. Apt: 3A | Ubicación: Zona piscina',
 'Nueva', 'Baja', DATEADD(day, -3, GETDATE()), 10, 1),

('Interfonos sin funcionar',
 'Los interfonos de los pisos del 1 al 5 del bloque C no funcionan desde ayer. Apt: 1A | Ubicación: Bloque C',
 'En Proceso', 'Alta', DATEADD(day, -4, GETDATE()), 7, 2),

('Grifo patio comunitario roto',
 'El grifo de riego del patio comunitario gotea continuamente. Apt: 1B | Ubicación: Patio',
 'Nueva', 'Media', DATEADD(day, -1, GETDATE()), 8, 2);
GO

-- Asignar proveedor a incidencias en proceso
UPDATE Incidencias SET id_proveedor = 1 WHERE id_incidencias = 1;  -- Ascensor → TecnoElevadores
UPDATE Incidencias SET id_proveedor = 3 WHERE id_incidencias = 2;  -- Fuga → FontaZar
UPDATE Incidencias SET id_proveedor = 4 WHERE id_incidencias = 6;  -- Interfonos → ElectroComunidad
GO

-- ── PAGOS ────────────────────────────────────────────────────

INSERT INTO Pagos (Concepto, Cantidad, FechaEmision, FechaVencimiento, FechaPago, Estado, id_user, id_piso) VALUES
-- María García (vecino 3) — piso 1
('Cuota comunidad Enero 2026',    75.00, '2026-01-01', '2026-01-31', '2026-01-15', 'Pagado',   3, 1),
('Cuota comunidad Febrero 2026',  75.00, '2026-02-01', '2026-02-28', '2026-02-12', 'Pagado',   3, 1),
('Cuota comunidad Marzo 2026',    75.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',3, 1),
('Derrama ascensor 2026',        300.00, '2026-01-15', '2026-06-30', NULL,          'Pendiente',3, 1),

-- Carlos López (vecino 4) — piso 1
('Cuota comunidad Enero 2026',    75.00, '2026-01-01', '2026-01-31', '2026-01-20', 'Pagado',   4, 1),
('Cuota comunidad Febrero 2026',  75.00, '2026-02-01', '2026-02-28', NULL,          'Vencido',  4, 1),
('Cuota comunidad Marzo 2026',    75.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',4, 1),

-- Ana Martínez (vecino 5) — piso 1
('Cuota comunidad Enero 2026',    75.00, '2026-01-01', '2026-01-31', '2026-01-10', 'Pagado',   5, 1),
('Cuota comunidad Febrero 2026',  75.00, '2026-02-01', '2026-02-28', '2026-02-08', 'Pagado',   5, 1),
('Cuota comunidad Marzo 2026',    75.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',5, 1),

-- Pedro Sánchez (vecino 6) — piso 1
('Cuota comunidad Enero 2026',    75.00, '2026-01-01', '2026-01-31', '2026-01-25', 'Pagado',   6, 1),
('Cuota comunidad Febrero 2026',  75.00, '2026-02-01', '2026-02-28', '2026-02-20', 'Pagado',   6, 1),
('Cuota comunidad Marzo 2026',    75.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',6, 1),
('Derrama ascensor 2026',        300.00, '2026-01-15', '2026-06-30', '2026-02-01', 'Pagado',   6, 1),

-- Laura Fernández (vecino 7) — piso 2
('Cuota comunidad Enero 2026',    90.00, '2026-01-01', '2026-01-31', '2026-01-18', 'Pagado',   7, 2),
('Cuota comunidad Febrero 2026',  90.00, '2026-02-01', '2026-02-28', NULL,          'Vencido',  7, 2),
('Cuota comunidad Marzo 2026',    90.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',7, 2),

-- Jorge Ruiz (vecino 8) — piso 2
('Cuota comunidad Enero 2026',    90.00, '2026-01-01', '2026-01-31', '2026-01-30', 'Pagado',   8, 2),
('Cuota comunidad Febrero 2026',  90.00, '2026-02-01', '2026-02-28', '2026-02-25', 'Pagado',   8, 2),
('Cuota comunidad Marzo 2026',    90.00, '2026-03-01', '2026-03-31', NULL,          'Pendiente',8, 2);
GO

-- ── MENSAJES (chat comunitario) ──────────────────────────────

INSERT INTO Mensajes (Contenido, Fecha_envio, id_user, id_piso, Nombre_usuario) VALUES
('Buenos días a todos. Recordad que mañana es la reunión de comunidad a las 19h.',
 DATEADD(day, -3, GETDATE()), 10, 1, 'Miguel Navarro'),
('Gracias por el aviso Miguel. ¿Se puede asistir online?',
 DATEADD(day, -3, GETDATE()), 3, 1, 'María García'),
('De momento será presencial, pero tomaremos acta para los que no puedan venir.',
 DATEADD(day, -3, GETDATE()), 10, 1, 'Miguel Navarro'),
('¿Alguien sabe cuándo van a arreglar el ascensor? Llevo dos días subiendo a pie al 5º.',
 DATEADD(day, -2, GETDATE()), 4, 1, 'Carlos López'),
('He llamado a TecnoElevadores, dicen que vienen mañana por la mañana.',
 DATEADD(day, -2, GETDATE()), 1, 1, 'Admin Jaime'),
('Perfecto, gracias por la gestión.',
 DATEADD(day, -2, GETDATE()), 4, 1, 'Carlos López'),
('Recordad también que el viernes hay corte de agua de 9 a 14h.',
 DATEADD(day, -1, GETDATE()), 1, 1, 'Admin Jaime'),
('Anotado. ¿El corte afecta también a los garajes?',
 DATEADD(day, -1, GETDATE()), 5, 1, 'Ana Martínez'),
('Sí, afecta a todo el edificio incluyendo garajes.',
 DATEADD(day, -1, GETDATE()), 1, 1, 'Admin Jaime'),
('Gracias por la info, prepararé agua antes.',
 DATEADD(hour, -2, GETDATE()), 6, 1, 'Pedro Sánchez'),
('¡Buenos días! ¿Alguien sabe si el gimnasio está disponible hoy?',
 DATEADD(hour, -1, GETDATE()), 3, 1, 'María García'),
('Sí, está disponible. He pasado hace un rato y estaba libre.',
 DATEADD(minute, -30, GETDATE()), 10, 1, 'Miguel Navarro');
GO

-- ── RESERVAS ─────────────────────────────────────────────────

INSERT INTO Reservas (id_user, id_zona, Fecha_reserva, Hora_inicio, Hora_fin) VALUES
(3,  1, DATEADD(day,  1, CAST(GETDATE() AS DATE)), '10:00', '12:00'),
(4,  1, DATEADD(day,  1, CAST(GETDATE() AS DATE)), '16:00', '18:00'),
(5,  3, DATEADD(day,  2, CAST(GETDATE() AS DATE)), '10:00', '12:00'),
(6,  3, DATEADD(day,  2, CAST(GETDATE() AS DATE)), '12:00', '14:00'),
(10, 2, DATEADD(day,  3, CAST(GETDATE() AS DATE)), '18:00', '20:00'),
(3,  4, DATEADD(day,  4, CAST(GETDATE() AS DATE)), '08:00', '10:00'),
(7,  5, DATEADD(day,  1, CAST(GETDATE() AS DATE)), '10:00', '12:00'),
(8,  6, DATEADD(day,  5, CAST(GETDATE() AS DATE)), '18:00', '20:00');
GO

-- ── DOCUMENTACIÓN ────────────────────────────────────────────

INSERT INTO Documentacion (Nombre_archivo, Tipo, Descripcion, Url_descarga, Fecha_subida, id_piso) VALUES
('Acta Reunion Enero 2026.pdf',
 'PDF', 'Acta de la reunión ordinaria de enero de 2026. Puntos tratados: presupuesto anual y obras.',
 '/uploads/acta-reunion-enero-2026.pdf', DATEADD(day, -45, GETDATE()), 1),

('Estatutos Comunidad Bajo B.pdf',
 'PDF', 'Estatutos vigentes de la comunidad de propietarios Bajo B.',
 '/uploads/estatutos-bajo-b.pdf', DATEADD(day, -180, GETDATE()), 1),

('Presupuesto Obras Ascensor 2026.pdf',
 'PDF', 'Presupuesto detallado para la reforma del ascensor del bloque A. Importe total: 15.000€',
 '/uploads/presupuesto-ascensor-2026.pdf', DATEADD(day, -20, GETDATE()), 1),

('Normas Piscina 2026.pdf',
 'PDF', 'Reglamento de uso de la piscina comunitaria para la temporada 2026.',
 '/uploads/normas-piscina-2026.pdf', DATEADD(day, -10, GETDATE()), 1),

('Acta Reunion Febrero 2026.pdf',
 'PDF', 'Acta de la reunión de febrero. Aprobación de la derrama para el ascensor.',
 '/uploads/acta-reunion-febrero-2026.pdf', DATEADD(day, -20, GETDATE()), 2),

('ITE Edificio Las Palmas.pdf',
 'PDF', 'Informe de la Inspección Técnica del Edificio Las Palmas. Resultado: Apto con deficiencias leves.',
 '/uploads/ite-las-palmas.pdf', DATEADD(day, -90, GETDATE()), 2);
GO

-- ── VALORACIONES DE PROVEEDORES ──────────────────────────────

INSERT INTO ValoracionesProveedores (id_proveedor, id_user, Puntuacion) VALUES
(1, 3,  5), (1, 4,  4), (1, 5,  4), (1, 6,  4), (1, 10, 4),  -- TecnoElevadores: media 4.2
(2, 3,  4), (2, 5,  3), (2, 7,  4), (2, 8,  4),               -- Limpiezas: media 3.75
(3, 4,  5), (3, 6,  5), (3, 8,  4),                            -- FontaZar: media 4.67
(4, 3,  4), (4, 7,  4),                                        -- ElectroComunidad: media 4.0
(5, 7,  5), (5, 8,  5), (5, 9,  5), (5, 11, 5), (5, 12, 4),   -- PinturasPro: media 4.8
(6, 3,  4), (6, 5,  5), (6, 9,  4),                            -- Cerrajería: media 4.33
(7, 7,  4), (7, 11, 3);                                        -- Jardinería: media 3.5
GO

-- Recalcular medias usando el stored procedure
EXEC sp_RecalcularCalificacion 1;
EXEC sp_RecalcularCalificacion 2;
EXEC sp_RecalcularCalificacion 3;
EXEC sp_RecalcularCalificacion 4;
EXEC sp_RecalcularCalificacion 5;
EXEC sp_RecalcularCalificacion 6;
EXEC sp_RecalcularCalificacion 7;
GO

-- ============================================================
--  9. VERIFICACIÓN FINAL
-- ============================================================

PRINT '──────────────────────────────────────────';
PRINT ' GesFincasDB creada y poblada correctamente';
PRINT '──────────────────────────────────────────';
SELECT 'Users'                   AS Tabla, COUNT(*) AS Registros FROM Users
UNION ALL
SELECT 'Pisos',                             COUNT(*) FROM Pisos
UNION ALL
SELECT 'UserPiso',                          COUNT(*) FROM UserPiso
UNION ALL
SELECT 'Proveedores',                       COUNT(*) FROM Proveedores
UNION ALL
SELECT 'PisoProveedor',                     COUNT(*) FROM PisoProveedor
UNION ALL
SELECT 'Zonas_Comunes',                     COUNT(*) FROM Zonas_Comunes
UNION ALL
SELECT 'Incidencias',                       COUNT(*) FROM Incidencias
UNION ALL
SELECT 'Pagos',                             COUNT(*) FROM Pagos
UNION ALL
SELECT 'Mensajes',                          COUNT(*) FROM Mensajes
UNION ALL
SELECT 'Reservas',                          COUNT(*) FROM Reservas
UNION ALL
SELECT 'Anuncios',                          COUNT(*) FROM Anuncios
UNION ALL
SELECT 'Documentacion',                     COUNT(*) FROM Documentacion
UNION ALL
SELECT 'ValoracionesProveedores',           COUNT(*) FROM ValoracionesProveedores;
GO mantenimiento de 10:00 a 12:00.', 'Media', 'https://via.placeholder.com/150');
