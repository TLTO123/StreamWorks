CREATE DATABASE StreamWorks;

CREATE TABLE EstadoUsuario(
idEstadoUsuario int identity(1,1),
Estado varchar(50) NOT NULL,
CONSTRAINT pkEstadoUsuario
PRIMARY KEY(idEstadoUsuario)
);

CREATE TABLE TipoUsuario(
idTipoUsuario int identity(1,1), 
tipoUsuario varchar(50) NOT NULL,
CONSTRAINT pkTipoUsuario
PRIMARY KEY(idTipoUsuario)
);


--IdMembresia: "M001"
CREATE TABLE Membresia(
idMembresia char(5),
membresia varchar(50) NOT NULL,
descripcion varchar(50) NOT NULL,
costo money NOT NULL,
cantidadPerfiles int NOT NULL,
calidadVideo varchar(25) NOT NULL,
CONSTRAINT pkMembresia 
PRIMARY KEY(idMembresia)
);

--IdUsuario: "U001"
CREATE TABLE Usuario(
idUsuario char(5) NOT NULL,
nombreUsuario varchar(50) NOT NULL,
nombres varchar(50) NOT NULL,
apellidos varchar(50) NOT NULL,
correo varchar(150) NOT NULL,
fechaNacimiento datetime NOT NULL,
edad int,
clave varchar(100) NOT NULL,
idMembresia char(5) NOT NULL,
idTipoUsuario int NOT NULL,
idEstadoUsuario INT NOT NULL,
CONSTRAINT pkUsuario
PRIMARY KEY(idUsuario),
CONSTRAINT fkMembresiaU 
FOREIGN KEY(idMembresia)
REFERENCES Membresia(idMembresia),
CONSTRAINT fkTipoU 
FOREIGN KEY(idTipoUsuario)
REFERENCES TipoUsuario(idTipoUsuario),
CONSTRAINT fkEstadoU
FOREIGN KEY(idEstadoUsuario)
REFERENCES EstadoUsuario(idEstadoUsuario)
);

--idPerfil:"PU001"
CREATE TABLE Perfil(
idPerfil char(5) NOT NULL,
nombrePerfil varchar(50) NOT NULL,
foto varchar(20) NOT NULL,
idUsuario char(5) NOT NULL,
CONSTRAINT pkPerfil
PRIMARY KEY(idPerfil),
CONSTRAINT fkUsuarioPerfil
FOREIGN KEY(idUsuario)
REFERENCES Usuario(idUsuario)
);

CREATE TABLE Historial(
idHistorial int identity(1,1),
idPerfil char(5) NOT NULL,
CONSTRAINT pkHistorial
PRIMARY KEY(idHistorial),
CONSTRAINT fkPerfilHistorial
FOREIGN KEY(idPerfil)
REFERENCES Perfil(idPerfil)
);

--idCategoria: "C001"
CREATE TABLE Categoria(
idCategoria char(5) NOT NULL,
nombreCategoria varchar(100) NOT NULL,
CONSTRAINT pkCategoria
PRIMARY KEY(idCategoria)
);

CREATE TABLE Descripcion(
idDescripcion int identity(1,1) NOT NULL,
descripcion varchar(900) NOT NULL,
año int NOT NULL,
CONSTRAINT pkDescripcion
PRIMARY KEY(idDescripcion)
);

CREATE TABLE DetalleCategoria(
idCategoria char(5) NOT NULL,
idDescripcion int NOT NULL,
CONSTRAINT pkCategoriaD 
FOREIGN KEY(idCategoria)
REFERENCES Categoria(IdCategoria),
CONSTRAINT pkDescripcionD
FOREIGN KEY(idDescripcion)
REFERENCES Descripcion(idDescripcion)
);

--idPelicula: "P001"
CREATE TABLE Pelicula(
idPelicula char(5) NOT NULL,
pelicula varchar(100) NOT NULL,
duracion varchar(50) NOT NULL,
idDescripcion int NOT NULL,
CONSTRAINT pkPelicula
PRIMARY KEY(idPelicula),
CONSTRAINT fkDescripcionP
FOREIGN KEY(idDescripcion)
REFERENCES Descripcion(idDescripcion)
);

--idSerie: "S001"
CREATE TABLE Serie(
idSerie char(5) NOT NULL,
serie varchar(100) NOT NULL,
idDescripcion int NOT NULL,
CONSTRAINT pkSerie 
PRIMARY KEY(idSerie),
CONSTRAINT fkDescripcionS
FOREIGN KEY(idDescripcion)
REFERENCES Descripcion(idDescripcion)
);

--idTemporada: "T001"
CREATE TABLE Temporada(
idTemporada char(5) NOT NULL,
nombreTemporada varchar(100) NOT NULL,
idSerie char(5) NOT NULL,
CONSTRAINT pkTemporada
PRIMARY KEY(idTemporada),
CONSTRAINT fkSerieT
FOREIGN KEY(idSerie)
REFERENCES Serie(idSerie)
);

--idCapitulo: "C001"
CREATE TABLE Capitulo(
idCapitulo char(5) NOT NULL,
nombreCapitulo varchar(100) NOT NULL,
descripcion varchar(900) NOT NULL,
idTemporada char(5) NOT NULL,
CONSTRAINT pkCapitulo
PRIMARY KEY(idCapitulo),
CONSTRAINT fkTemporadaC
FOREIGN KEY(idTemporada)
REFERENCES Temporada(idTemporada)
);

CREATE TABLE DetalleHistorial(
idHistorial int NOT NULL,
idDescripcion int NOT NULL,
CONSTRAINT fkHistorialD
FOREIGN KEY(idHistorial)
REFERENCES Historial(idHistorial),
CONSTRAINT fkDescripcionD
FOREIGN KEY(idDescripcion)
REFERENCES Descripcion(idDescripcion)
);

--Inserciones

INSERT INTO EstadoUsuario(Estado)
VALUES('Activo'),
	  ('Inactivo');

INSERT INTO TipoUsuario(tipoUsuario)
VALUES('Administrador'),
	  ('Cliente');

INSERT INTO Membresia(idMembresia,membresia,descripcion,costo,cantidadPerfiles,calidadVideo)
VALUES('M1','Básico','720p',4.99,1,'Buena'),
('M3','Premium','4k + HDR',10.99,4,'Excepcional'),
('M2','Estandar','1080p',7.99,2,'Muy buena');

INSERT INTO Descripcion(descripcion,año)
VALUES('Narra la historia de Joseph Cooper, un granjero que trabajó como astronauta de la NASA, quien debe volver a colocarse su traje de viajero espacial para ir en un viaje casi sin retorno con el fin de salvar a la humanidad de la degradación ambiental que aqueja a la tierra',2014);

INSERT INTO Pelicula(idPelicula,pelicula,duracion,idDescripcion)
VALUES('P1','Interstellar','2 horas con 49 minutos',1);

--Restricciones

-- Estado y tipo de usuario por defecto
ALTER TABLE Usuario
ADD CONSTRAINT dfMembresia
DEFAULT 'M1' for idMembresia,
CONSTRAINT dfIdUsuario
DEFAULT 'Z' FOR idUsuario,
CONSTRAINT dfEstado
DEFAULT 1 FOR idEstadoUsuario,
CONSTRAINT dfTipo
DEFAULT 1 FOR idTipoUsuario;

-- Procedimientos almacenados o triggers

CREATE TRIGGER generarIdUsuario
ON Usuario
AFTER INSERT 
AS
UPDATE Usuario SET idUsuario = CONCAT('U',(SELECT CAST((SELECT COUNT(idUsuario)
FROM Usuario WHERE idUsuario NOT LIKE 'Z%') AS int)+1))
WHERE idUsuario='Z';

--JWT
SELECT LEN('AB90CE90-DD2D-4DA0-AD8D-8FED0920A96D');
