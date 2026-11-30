PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Boleto;
DROP TABLE IF EXISTS Evento;
DROP TABLE IF EXISTS Usuario;
DROP TABLE IF EXISTS Rol;

CREATE TABLE Rol (
	Id INTEGER NOT NULL CONSTRAINT PK_Rol PRIMARY KEY AUTOINCREMENT,
	Nombre TEXT NOT NULL,
	CONSTRAINT UQ_Rol_Nombre UNIQUE (Nombre)
);

CREATE TABLE Usuario (
	Id INTEGER NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY AUTOINCREMENT,
	Nombre TEXT NOT NULL,
	Correo TEXT NOT NULL,
	Contrasena TEXT NOT NULL,
	FKRol INTEGER NOT NULL,
	FechaCreacion DATETIME NOT NULL DEFAULT (datetime('now', 'localtime')),
	CONSTRAINT UQ_Usuario_Correo UNIQUE (Correo),
	CONSTRAINT FK_Usuario_Rol FOREIGN KEY (FKRol) REFERENCES Rol(Id)
);

CREATE TABLE Evento (
	Id INTEGER NOT NULL CONSTRAINT PK_Evento PRIMARY KEY AUTOINCREMENT,
	Nombre TEXT NOT NULL,
	Descripcion TEXT NOT NULL,
	Lugar TEXT NOT NULL,
	Fecha DATETIME NOT NULL,
	Precio DECIMAL(10,2) NOT NULL,
	Banner TEXT NOT NULL,
	FechaCreacion DATETIME NOT NULL DEFAULT (datetime('now', 'localtime')),
	CONSTRAINT UQ_Evento_Nombre_Fecha UNIQUE (Nombre, Fecha),
	CONSTRAINT CK_Evento_Precio CHECK (Precio >= 0)
);

CREATE TABLE Boleto (
	Id INTEGER NOT NULL CONSTRAINT PK_Boleto PRIMARY KEY AUTOINCREMENT,
	FKEvento INTEGER NOT NULL,
	FKUsuario INTEGER NOT NULL,
	Fila TEXT NOT NULL,
	Numero INTEGER NOT NULL,
	FechaCompra DATETIME NOT NULL DEFAULT (datetime('now', 'localtime')),
	CONSTRAINT FK_Boleto_Evento FOREIGN KEY (FKEvento) REFERENCES Evento(Id),
	CONSTRAINT FK_Boleto_Usuario FOREIGN KEY (FKUsuario) REFERENCES Usuario(Id),
	CONSTRAINT UQ_Boleto_Asiento UNIQUE (FKEvento, Fila, Numero),
	CONSTRAINT CK_Boleto_Fila CHECK (Fila BETWEEN 'A' AND 'J'),
	CONSTRAINT CK_Boleto_Numero CHECK (Numero BETWEEN 1 AND 10)
);

CREATE INDEX IX_Boleto_FKUsuario ON Boleto(FKUsuario);

INSERT INTO Rol (Nombre) VALUES
('Administrador'),
('Cliente');

-- Contraseñas: admin@eventoscr.com = Admin1234 | cliente@eventoscr.com = Cliente1234
INSERT INTO Usuario (Nombre, Correo, Contrasena, FKRol) VALUES
('Administrador General', 'admin@eventoscr.com', '$2a$11$RUEA/cCKjXxYHZPVzRRZIeFAVJtyzdiVqLdJ5tgwI47nq9UYkfanG', 1),
('María Fernández', 'cliente@eventoscr.com', '$2a$11$FIo55Y33Zk8y5SVPh8P7O.tMQSj6w0r3j9hnrkvZa1MXEtYu.PUmq', 2);

INSERT INTO Evento (Nombre, Descripcion, Lugar, Fecha, Precio, Banner) VALUES
('Noche de jazz en el Teatro', 'Un recorrido por el jazz latino con músicos nacionales, en una función íntima de dos horas.', 'Teatro Nacional, San José', '2027-01-23 20:00:00', 15000, '/img/eventos/jazz.svg'),
('Concierto sinfónico de verano', 'La orquesta de cámara interpreta clásicos de temporada y piezas de compositores costarricenses.', 'Teatro Popular Melico Salazar, San José', '2027-02-06 19:00:00', 12000, '/img/eventos/sinfonica.svg'),
('Stand-up: Pura Vida en tarima', 'Tres comediantes nacionales con humor sobre la vida diaria en Costa Rica. Recomendado para mayores de 15 años.', 'Auditorio Nacional, San José', '2027-02-20 21:00:00', 9000, '/img/eventos/comedia.svg'),
('Sesión acústica en el bosque nuboso', 'Música acústica al atardecer rodeados de naturaleza. Incluye bebida caliente de bienvenida.', 'Monteverde, Puntarenas', '2027-03-13 17:00:00', 18000, '/img/eventos/acustico.svg'),
('Cata de café de altura', 'Catadores certificados guían una degustación de cafés de Tarrazú, Naranjo y Orosi.', 'Finca cafetalera, Naranjo', '2027-01-16 10:00:00', 25000, '/img/eventos/cafe.svg'),
('Feria gastronómica de Cartago', 'Comidas típicas, música en vivo y productores locales.', 'Plaza Mayor, Cartago', '2026-11-14 11:00:00', 5000, '/img/eventos/feria.svg');

-- La cata de cafe queda vendida (100 asientos) para mostrar un evento agotado
WITH RECURSIVE Asiento(Indice) AS (
	SELECT 0
	UNION ALL
	SELECT Indice + 1 FROM Asiento WHERE Indice < 99
)
INSERT INTO Boleto (FKEvento, FKUsuario, Fila, Numero)
SELECT 5, 2, char(65 + Indice / 10), Indice % 10 + 1 FROM Asiento;

INSERT INTO Boleto (FKEvento, FKUsuario, Fila, Numero) VALUES
(1, 2, 'C', 5),
(1, 2, 'C', 6),
(1, 1, 'A', 1),
(2, 2, 'E', 3),
(6, 2, 'B', 7);
