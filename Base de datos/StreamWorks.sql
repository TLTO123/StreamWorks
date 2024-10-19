CREATE DATABASE StreamWorks;
USE StreamWorks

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
ON UPDATE CASCADE ON DELETE CASCADE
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
ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE TABLE Historial(
idHistorial int identity(1,1),
idPerfil char(5) NOT NULL,
CONSTRAINT pkHistorial
PRIMARY KEY(idHistorial),
CONSTRAINT fkPerfilHistorial
FOREIGN KEY(idPerfil)
REFERENCES Perfil(idPerfil)
ON UPDATE CASCADE ON DELETE CASCADE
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
ON UPDATE CASCADE ON DELETE CASCADE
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
ON UPDATE CASCADE ON DELETE CASCADE

);

ALTER TABLE Pelicula
ADD ImagenUrl NVARCHAR(255) NULL;


--idSerie: "S1"
CREATE TABLE Serie(
idSerie char(5) NOT NULL,
serie varchar(100) NOT NULL,
idDescripcion int NOT NULL,
CONSTRAINT pkSerie 
PRIMARY KEY(idSerie),
CONSTRAINT fkDescripcionS
FOREIGN KEY(idDescripcion)
REFERENCES Descripcion(idDescripcion)
ON UPDATE CASCADE ON DELETE CASCADE
);

ALTER TABLE Serie
ADD ImagenUrl NVARCHAR(255) NULL;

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
ON UPDATE CASCADE ON DELETE CASCADE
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
ON UPDATE CASCADE ON DELETE CASCADE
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
ON UPDATE CASCADE ON DELETE CASCADE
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
VALUES('Narra la historia de Joseph Cooper, un granjero que trabajó como astronauta de la NASA, quien debe volver a colocarse su traje de viajero espacial para ir en un viaje casi sin retorno con el fin de salvar a la humanidad de la degradación ambiental que aqueja a la tierra',2014),
('Narra la historia de Dom Cobb, un ladrón especializado en robar secretos del subconsciente de las personas a través de los sueños, quien se enfrenta a su última misión con la esperanza de recuperar su vida normal', 2010),
('El Caballero de la Noche se enfrenta a su mayor desafío cuando el Joker, un villano anárquico, desata el caos en Gotham, poniendo a prueba la moral y la ética del propio Batman', 2008),
('Jake Sully, un exmarine parapléjico, es enviado al planeta Pandora, donde se ve inmerso en un conflicto entre los humanos y los nativos Navi. Su lealtad será puesta a prueba mientras lucha por ambos mundos', 2009),
('Neo, un pirata informático, descubre la verdadera naturaleza de la realidad: la Matrix, un mundo simulado controlado por máquinas. Junto a un grupo de rebeldes, lucha para liberar a la humanidad', 1999),
('La épica conclusión de la trilogía de El Señor de los Anillos. Frodo y Sam se acercan al Monte del Destino para destruir el Anillo Único, mientras que los ejércitos de Gondor y Rohan luchan contra Sauron', 2003),
('Forrest Gump, un hombre con un coeficiente intelectual bajo pero con una gran bondad y corazón, vive eventos históricos y conmovedores mientras busca el amor y su lugar en el mundo', 1994),
('Un maestro de química diagnosticado con cáncer terminal se asocia con un exalumno para fabricar y vender metanfetamina con el fin de asegurar el futuro de su familia', 2008),
('La historia épica de varias familias nobles en los Siete Reinos de Westeros mientras luchan por el control del Trono de Hierro', 2011),
('Un grupo de niños descubre secretos sobrenaturales en la pequeña ciudad de Hawkins, mientras buscan a su amigo desaparecido', 2016),
('Geralt de Rivia, un cazador de monstruos, lucha por encontrar su lugar en un mundo donde los humanos a menudo son más perversos que las bestias', 2019),
('En una galaxia muy, muy lejana, un solitario cazador de recompensas conocido como el Mandaloriano intenta sobrevivir mientras cuida a un misterioso niño', 2019),
('La serie dramatiza la historia real del desastre nuclear de Chernobyl y los esfuerzos heroicos para contener el daño mientras luchan con las mentiras del gobierno', 2019),
('Narra la vida y reinado de la reina Isabel II del Reino Unido, mostrando eventos históricos y personales clave a lo largo de las décadas', 2016);


INSERT INTO Pelicula(idPelicula,pelicula,duracion,idDescripcion, ImagenUrl)
VALUES('P1','Interstellar','2 horas con 49 minutos',1, '/images/interstellar.jpg'),
		('P2', 'El Origen', '2 horas con 28 minutos', 2, '/images/inception.jpg'),
		('P3', 'El Caballero de la Noche', '2 horas con 32 minutos', 3, '/images/thedarkknight.jpg'),
		('P4', 'Avatar', '2 horas con 42 minutos', 4, '/images/avatar.jpg'),
		('P5', 'Matrix', '2 horas con 16 minutos', 5, '/images/thematrix.jpg'),
		('P6', 'El Señor de los Anillos: El Retorno del Rey', '3 horas con 21 minutos', 6, '/images/lotr_returnoftheking.jpg'),
		('P7', 'Forrest Gump', '2 horas con 22 minutos', 7, '/images/forrestgump.jpg');

INSERT INTO Serie(idSerie, serie, idDescripcion, ImagenUrl)
VALUES
('S1', 'Breaking Bad', 8, '/images/breakingbad.jpg'),
('S2', 'Game of Thrones', 9, '/images/gameofthrones.jpg'),
('S3', 'Stranger Things', 10, '/images/strangerthings.jpg'),
('S4', 'The Witcher', 11, '/images/thewitcher.jpg'),
('S5', 'The Mandalorian', 12, '/images/themandalorian.jpg'),
('S6', 'Chernobyl', 13, '/images/chernobyl.jpg'),
('S7', 'The Crown', 14, '/images/thecrown.jpg');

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
GO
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
