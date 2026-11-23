USE master;
GO

IF DB_ID('EventosCostaRica') IS NOT NULL
BEGIN
	ALTER DATABASE EventosCostaRica SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
	DROP DATABASE EventosCostaRica;
END
GO

CREATE DATABASE EventosCostaRica;
GO

USE EventosCostaRica;
GO

CREATE TABLE Rol (
	Id INT IDENTITY(1,1) NOT NULL,
	Nombre NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_Rol PRIMARY KEY (Id),
	CONSTRAINT UQ_Rol_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE Usuario (
	Id INT IDENTITY(1,1) NOT NULL,
	Nombre NVARCHAR(100) NOT NULL,
	Correo NVARCHAR(150) NOT NULL,
	Contrasena NVARCHAR(200) NOT NULL,
	FKRol INT NOT NULL,
	FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT PK_Usuario PRIMARY KEY (Id),
	CONSTRAINT UQ_Usuario_Correo UNIQUE (Correo),
	CONSTRAINT FK_Usuario_Rol FOREIGN KEY (FKRol) REFERENCES Rol(Id)
);
GO

CREATE TABLE Evento (
	Id INT IDENTITY(1,1) NOT NULL,
	Nombre NVARCHAR(150) NOT NULL,
	Descripcion NVARCHAR(1000) NOT NULL,
	Lugar NVARCHAR(150) NOT NULL,
	Fecha DATETIME NOT NULL,
	Precio DECIMAL(10,2) NOT NULL,
	Banner NVARCHAR(500) NOT NULL,
	FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT PK_Evento PRIMARY KEY (Id),
	CONSTRAINT UQ_Evento_Nombre_Fecha UNIQUE (Nombre, Fecha),
	CONSTRAINT CK_Evento_Precio CHECK (Precio >= 0)
);
GO

CREATE TABLE Boleto (
	Id INT IDENTITY(1,1) NOT NULL,
	FKEvento INT NOT NULL,
	FKUsuario INT NOT NULL,
	Fila CHAR(1) NOT NULL,
	Numero INT NOT NULL,
	FechaCompra DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT PK_Boleto PRIMARY KEY (Id),
	CONSTRAINT FK_Boleto_Evento FOREIGN KEY (FKEvento) REFERENCES Evento(Id),
	CONSTRAINT FK_Boleto_Usuario FOREIGN KEY (FKUsuario) REFERENCES Usuario(Id),
	CONSTRAINT UQ_Boleto_Asiento UNIQUE (FKEvento, Fila, Numero),
	CONSTRAINT CK_Boleto_Fila CHECK (Fila BETWEEN 'A' AND 'J'),
	CONSTRAINT CK_Boleto_Numero CHECK (Numero BETWEEN 1 AND 10)
);
GO

CREATE INDEX IX_Boleto_FKUsuario ON Boleto(FKUsuario);
GO

INSERT INTO Rol (Nombre) VALUES
(N'Administrador'),
(N'Cliente');
GO

-- Contraseñas: admin@eventoscr.com = Admin1234 | cliente@eventoscr.com = Cliente1234
INSERT INTO Usuario (Nombre, Correo, Contrasena, FKRol) VALUES
(N'Administrador General', N'admin@eventoscr.com', N'$2a$11$RUEA/cCKjXxYHZPVzRRZIeFAVJtyzdiVqLdJ5tgwI47nq9UYkfanG', 1),
(N'María Fernández', N'cliente@eventoscr.com', N'$2a$11$FIo55Y33Zk8y5SVPh8P7O.tMQSj6w0r3j9hnrkvZa1MXEtYu.PUmq', 2);
GO

-- Las fechas se calculan a partir del dia en que se ejecuta el script
DECLARE @Hoy DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);

INSERT INTO Evento (Nombre, Descripcion, Lugar, Fecha, Precio, Banner) VALUES
(N'Noche de jazz en el Teatro', N'Un recorrido por el jazz latino con músicos nacionales, en una función íntima de dos horas.', N'Teatro Nacional, San José', DATEADD(HOUR, 20, DATEADD(DAY, 12, @Hoy)), 15000, N'/img/eventos/jazz.svg'),
(N'Concierto sinfónico de fin de año', N'La orquesta de cámara interpreta clásicos de temporada y piezas de compositores costarricenses.', N'Teatro Popular Melico Salazar, San José', DATEADD(HOUR, 19, DATEADD(DAY, 25, @Hoy)), 12000, N'/img/eventos/sinfonica.svg'),
(N'Stand-up: Pura Vida en tarima', N'Tres comediantes nacionales con humor sobre la vida diaria en Costa Rica. Recomendado para mayores de 15 años.', N'Auditorio Nacional, San José', DATEADD(HOUR, 21, DATEADD(DAY, 40, @Hoy)), 9000, N'/img/eventos/comedia.svg'),
(N'Sesión acústica en el bosque nuboso', N'Música acústica al atardecer rodeados de naturaleza. Incluye bebida caliente de bienvenida.', N'Monteverde, Puntarenas', DATEADD(HOUR, 17, DATEADD(DAY, 60, @Hoy)), 18000, N'/img/eventos/acustico.svg'),
(N'Cata de café de altura', N'Catadores certificados guían una degustación de cafés de Tarrazú, Naranjo y Orosi.', N'Finca cafetalera, Naranjo', DATEADD(HOUR, 10, DATEADD(DAY, 8, @Hoy)), 25000, N'/img/eventos/cafe.svg'),
(N'Feria gastronómica de Cartago', N'Comidas típicas, música en vivo y productores locales.', N'Plaza Mayor, Cartago', DATEADD(HOUR, 11, DATEADD(DAY, -15, @Hoy)), 5000, N'/img/eventos/feria.svg');
GO

-- La cata de cafe queda vendida (100 asientos) para mostrar un evento agotado
DECLARE @Fila INT = 0;
DECLARE @Numero INT;

WHILE @Fila < 10
BEGIN
	SET @Numero = 1;
	WHILE @Numero <= 10
	BEGIN
		INSERT INTO Boleto (FKEvento, FKUsuario, Fila, Numero) VALUES (5, 2, CHAR(65 + @Fila), @Numero);
		SET @Numero = @Numero + 1;
	END
	SET @Fila = @Fila + 1;
END
GO

INSERT INTO Boleto (FKEvento, FKUsuario, Fila, Numero) VALUES
(1, 2, 'C', 5),
(1, 2, 'C', 6),
(1, 1, 'A', 1),
(2, 2, 'E', 3),
(6, 2, 'B', 7);
GO
