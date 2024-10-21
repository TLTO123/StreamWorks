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
foto varchar(800) NOT NULL,
idUsuario char(5) NOT NULL,
estado int NOT NULL,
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

--idTemporada: "T1S1"
CREATE TABLE Temporada(
idTemporada char(10) NOT NULL,
nombreTemporada varchar(100) NOT NULL,
idSerie char(5) NOT NULL,
CONSTRAINT pkTemporada
PRIMARY KEY(idTemporada),
CONSTRAINT fkSerieT
FOREIGN KEY(idSerie)
REFERENCES Serie(idSerie)
ON UPDATE CASCADE ON DELETE CASCADE
);

--idCapitulo: "C1T1S1"
CREATE TABLE Capitulo(
idCapitulo char(10) NOT NULL,
nombreCapitulo varchar(100) NOT NULL,
descripcion varchar(900) NOT NULL,
idTemporada char(10) NOT NULL,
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



select * from Perfil
/*
-- Perfiles
INSERT INTO perfil(idPerfil,nombrePerfil,foto,idUsuario)
VALUES('PE1','Fer15','profile.png','U1');
*/

-- Temporadas y capítulos de "Breaking Bad"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S1', 'Temporada 1', 'S1'),
('T2S1', 'Temporada 2', 'S1'),
('T3S1', 'Temporada 3', 'S1');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S1', 'Piloto', 'Primer capítulo de Breaking Bad', 'T1S1'),
('C2T1S1', 'El Gato en la Bolsa', 'Segundo capítulo de Breaking Bad', 'T1S1'),
('C3T1S1', '…And the Bags in the River', 'Tercer capítulo de Breaking Bad', 'T1S1'),
('C4T1S1', 'Cáncer', 'Cuarto capítulo de Breaking Bad', 'T1S1'),
('C5T1S1', 'Gray Matter', 'Quinto capítulo de Breaking Bad', 'T1S1'),

('C1T2S1', 'Seven Thirty-Seven', 'Primer capítulo de la temporada 2 de Breaking Bad', 'T2S1'),
('C2T2S1', 'Grilled', 'Segundo capítulo de la temporada 2 de Breaking Bad', 'T2S1'),
('C3T2S1', 'Bit by a Dead Bee', 'Tercer capítulo de la temporada 2 de Breaking Bad', 'T2S1'),
('C4T2S1', 'Down', 'Cuarto capítulo de la temporada 2 de Breaking Bad', 'T2S1'),
('C5T2S1', 'Breakage', 'Quinto capítulo de la temporada 2 de Breaking Bad', 'T2S1'),

('C1T3S1', 'No Más', 'Primer capítulo de la temporada 3 de Breaking Bad', 'T3S1'),
('C2T3S1', 'Caballo Sin Nombre', 'Segundo capítulo de la temporada 3 de Breaking Bad', 'T3S1'),
('C3T3S1', 'IFT', 'Tercer capítulo de la temporada 3 de Breaking Bad', 'T3S1'),
('C4T3S1', 'Green Light', 'Cuarto capítulo de la temporada 3 de Breaking Bad', 'T3S1'),
('C5T3S1', 'Mas', 'Quinto capítulo de la temporada 3 de Breaking Bad', 'T3S1');

-- Temporadas y capítulos de "Game of Thrones"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S2', 'Temporada 1', 'S2'),
('T2S2', 'Temporada 2', 'S2'),
('T3S2', 'Temporada 3', 'S2');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S2', 'Winter Is Coming', 'Primer capítulo de Game of Thrones', 'T1S2'),
('C2T1S2', 'The Kingsroad', 'Segundo capítulo de Game of Thrones', 'T1S2'),
('C3T1S2', 'Lord Snow', 'Tercer capítulo de Game of Thrones', 'T1S2'),
('C4T1S2', 'Cripples, Bastards, and Broken Things', 'Cuarto capítulo de Game of Thrones', 'T1S2'),
('C5T1S2', 'The Wolf and the Lion', 'Quinto capítulo de Game of Thrones', 'T1S2'),

('C1T2S2', 'The North Remembers', 'Primer capítulo de la temporada 2 de Game of Thrones', 'T2S2'),
('C2T2S2', 'The Night Lands', 'Segundo capítulo de la temporada 2 de Game of Thrones', 'T2S2'),
('C3T2S2', 'What Is Dead May Never Die', 'Tercer capítulo de la temporada 2 de Game of Thrones', 'T2S2'),
('C4T2S2', 'Garden of Bones', 'Cuarto capítulo de la temporada 2 de Game of Thrones', 'T2S2'),
('C5T2S2', 'The Ghost of Harrenhal', 'Quinto capítulo de la temporada 2 de Game of Thrones', 'T2S2'),

('C1T3S2', 'Valar Dohaeris', 'Primer capítulo de la temporada 3 de Game of Thrones', 'T3S2'),
('C2T3S2', 'Dark Wings, Dark Words', 'Segundo capítulo de la temporada 3 de Game of Thrones', 'T3S2'),
('C3T3S2', 'Walk of Punishment', 'Tercer capítulo de la temporada 3 de Game of Thrones', 'T3S2'),
('C4T3S2', 'And Now His Watch Is Ended', 'Cuarto capítulo de la temporada 3 de Game of Thrones', 'T3S2'),
('C5T3S2', 'Kissed by Fire', 'Quinto capítulo de la temporada 3 de Game of Thrones', 'T3S2');

-- Temporadas y capítulos de "Stranger Things"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S3', 'Temporada 1', 'S3'),
('T2S3', 'Temporada 2', 'S3'),
('T3S3', 'Temporada 3', 'S3');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S3', 'The Vanishing of Will Byers', 'Primer capítulo de Stranger Things', 'T1S3'),
('C2T1S3', 'The Weirdo on Maple Street', 'Segundo capítulo de Stranger Things', 'T1S3'),
('C3T1S3', 'Holly, Jolly', 'Tercer capítulo de Stranger Things', 'T1S3'),
('C4T1S3', 'The Body', 'Cuarto capítulo de Stranger Things', 'T1S3'),
('C5T1S3', 'The Flea and the Acrobat', 'Quinto capítulo de Stranger Things', 'T1S3'),

('C1T2S3', 'MADMAX', 'Primer capítulo de la temporada 2 de Stranger Things', 'T2S3'),
('C2T2S3', 'Trick or Treat, Freak', 'Segundo capítulo de la temporada 2 de Stranger Things', 'T2S3'),
('C3T2S3', 'The Pollywog', 'Tercer capítulo de la temporada 2 de Stranger Things', 'T2S3'),
('C4T2S3', 'Will the Wise', 'Cuarto capítulo de la temporada 2 de Stranger Things', 'T2S3'),
('C5T2S3', 'Dig Dug', 'Quinto capítulo de la temporada 2 de Stranger Things', 'T2S3'),

('C1T3S3', 'Suzie, Do You Copy?', 'Primer capítulo de la temporada 3 de Stranger Things', 'T3S3'),
('C2T3S3', 'The Mall Rats', 'Segundo capítulo de la temporada 3 de Stranger Things', 'T3S3'),
('C3T3S3', 'The Case of the Missing Lifeguard', 'Tercer capítulo de la temporada 3 de Stranger Things', 'T3S3'),
('C4T3S3', 'The Sauna Test', 'Cuarto capítulo de la temporada 3 de Stranger Things', 'T3S3'),
('C5T3S3', 'The Flayed', 'Quinto capítulo de la temporada 3 de Stranger Things', 'T3S3');

-- Temporadas y capítulos de "The Witcher"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S4', 'Temporada 1', 'S4'),
('T2S4', 'Temporada 2', 'S4'),
('T3S4', 'Temporada 3', 'S4');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S4', 'The Ends Beginning', 'Primer capítulo de The Witcher', 'T1S4'),
('C2T1S4', 'Four Marks', 'Segundo capítulo de The Witcher', 'T1S4'),
('C3T1S4', 'Betrayer Moon', 'Tercer capítulo de The Witcher', 'T1S4'),
('C4T1S4', 'Of Banquets, Bastards and Burials', 'Cuarto capítulo de The Witcher', 'T1S4'),
('C5T1S4', 'Bottled Appetites', 'Quinto capítulo de The Witcher', 'T1S4'),

('C1T2S4', 'A Grain of Truth', 'Primer capítulo de la temporada 2 de The Witcher', 'T2S4'),
('C2T2S4', 'Kaer Morhen', 'Segundo capítulo de la temporada 2 de The Witcher', 'T2S4'),
('C3T2S4', 'What Is Lost', 'Tercer capítulo de la temporada 2 de The Witcher', 'T2S4'),
('C4T2S4', 'Redanian Intelligence', 'Cuarto capítulo de la temporada 2 de The Witcher', 'T2S4'),
('C5T2S4', 'Turn Your Back', 'Quinto capítulo de la temporada 2 de The Witcher', 'T2S4'),

('C1T3S4', 'Reckoning', 'Primer capítulo de la temporada 3 de The Witcher', 'T3S4'),
('C2T3S4', 'Unbound', 'Segundo capítulo de la temporada 3 de The Witcher', 'T3S4'),
('C3T3S4', 'Exile', 'Tercer capítulo de la temporada 3 de The Witcher', 'T3S4'),
('C4T3S4', 'Illusions', 'Cuarto capítulo de la temporada 3 de The Witcher', 'T3S4'),
('C5T3S4', 'Endgame', 'Quinto capítulo de la temporada 3 de The Witcher', 'T3S4');

-- Temporadas y capítulos de "The Mandalorian"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S5', 'Temporada 1', 'S5'),
('T2S5', 'Temporada 2', 'S5'),
('T3S5', 'Temporada 3', 'S5');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S5', 'Chapter 1: The Mandalorian', 'Primer capítulo de The Mandalorian', 'T1S5'),
('C2T1S5', 'Chapter 2: The Child', 'Segundo capítulo de The Mandalorian', 'T1S5'),
('C3T1S5', 'Chapter 3: The Sin', 'Tercer capítulo de The Mandalorian', 'T1S5'),
('C4T1S5', 'Chapter 4: Sanctuary', 'Cuarto capítulo de The Mandalorian', 'T1S5'),
('C5T1S5', 'Chapter 5: The Gunslinger', 'Quinto capítulo de The Mandalorian', 'T1S5'),

('C1T2S5', 'Chapter 9: The Marshal', 'Primer capítulo de la temporada 2 de The Mandalorian', 'T2S5'),
('C2T2S5', 'Chapter 10: The Passenger', 'Segundo capítulo de la temporada 2 de The Mandalorian', 'T2S5'),
('C3T2S5', 'Chapter 11: The Heiress', 'Tercer capítulo de la temporada 2 de The Mandalorian', 'T2S5'),
('C4T2S5', 'Chapter 12: The Siege', 'Cuarto capítulo de la temporada 2 de The Mandalorian', 'T2S5'),
('C5T2S5', 'Chapter 13: The Jedi', 'Quinto capítulo de la temporada 2 de The Mandalorian', 'T2S5'),

('C1T3S5', 'Chapter 17: The Apostate', 'Primer capítulo de la temporada 3 de The Mandalorian', 'T3S5'),
('C2T3S5', 'Chapter 18: The Mines of Mandalore', 'Segundo capítulo de la temporada 3 de The Mandalorian', 'T3S5'),
('C3T3S5', 'Chapter 19: The Convert', 'Tercer capítulo de la temporada 3 de The Mandalorian', 'T3S5'),
('C4T3S5', 'Chapter 20: The Foundling', 'Cuarto capítulo de la temporada 3 de The Mandalorian', 'T3S5'),
('C5T3S5', 'Chapter 21: The Pirate', 'Quinto capítulo de la temporada 3 de The Mandalorian', 'T3S5');

-- Temporadas y capítulos de "Chernobyl"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S6', 'Temporada 1', 'S6'),
('T2S6', 'Temporada 2', 'S6'),
('T3S6', 'Temporada 3', 'S6');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S6', '1:23:45', 'Primer capítulo de Chernobyl', 'T1S6'),
('C2T1S6', 'Please Remain Calm', 'Segundo capítulo de Chernobyl', 'T1S6'),
('C3T1S6', 'Open Wide, O Earth', 'Tercer capítulo de Chernobyl', 'T1S6'),
('C4T1S6', 'The Happiness of All Mankind', 'Cuarto capítulo de Chernobyl', 'T1S6'),
('C5T1S6', 'Vichnaya Pamyat', 'Quinto capítulo de Chernobyl', 'T1S6');

-- Temporadas y capítulos de "The Crown"
INSERT INTO Temporada (idTemporada, nombreTemporada, idSerie)
VALUES 
('T1S7', 'Temporada 1', 'S7'),
('T2S7', 'Temporada 2', 'S7'),
('T3S7', 'Temporada 3', 'S7');

INSERT INTO Capitulo (idCapitulo, nombreCapitulo, descripcion, idTemporada)
VALUES
('C1T1S7', 'Wolferton Splash', 'Primer capítulo de The Crown', 'T1S7'),
('C2T1S7', 'Hyde Park Corner', 'Segundo capítulo de The Crown', 'T1S7'),
('C3T1S7', 'Windsor', 'Tercer capítulo de The Crown', 'T1S7'),
('C4T1S7', 'Act of God', 'Cuarto capítulo de The Crown', 'T1S7'),
('C5T1S7', 'Smoke and Mirrors', 'Quinto capítulo de The Crown', 'T1S7'),

('C1T2S7', 'Misadventure', 'Primer capítulo de la temporada 2 de The Crown', 'T2S7'),
('C2T2S7', 'A Company of Men', 'Segundo capítulo de la temporada 2 de The Crown', 'T2S7'),
('C3T2S7', 'Lisbon', 'Tercer capítulo de la temporada 2 de The Crown', 'T2S7'),
('C4T2S7', 'Beryl', 'Cuarto capítulo de la temporada 2 de The Crown', 'T2S7'),
('C5T2S7', 'Vergangenheit', 'Quinto capítulo de la temporada 2 de The Crown', 'T2S7'),

('C1T3S7', 'Olding', 'Primer capítulo de la temporada 3 de The Crown', 'T3S7'),
('C2T3S7', 'Margaretology', 'Segundo capítulo de la temporada 3 de The Crown', 'T3S7'),
('C3T3S7', 'Aberfan', 'Tercer capítulo de la temporada 3 de The Crown', 'T3S7'),
('C4T3S7', 'Bubbikins', 'Cuarto capítulo de la temporada 3 de The Crown', 'T3S7'),
('C5T3S7', 'Coup', 'Quinto capítulo de la temporada 3 de The Crown', 'T3S7');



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

ALTER TABLE perfil
ADD CONSTRAINT dfPerfil
DEFAULT 'Z' FOR idPerfil;
go
-- Procedimientos almacenados o triggers
--Calcular la edad del usuario registrado
CREATE FUNCTION CalcularEdad(@fecha_nacimiento DATE)
RETURNS INT
AS
BEGIN
    DECLARE @edad INT
    SET @edad = DATEDIFF(YEAR, @fecha_nacimiento, GETDATE())
    RETURN @edad
END;










CREATE TRIGGER generarIdPerfil
ON perfil
AFTER INSERT 
AS
UPDATE perfil SET idPerfil = CONCAT('PE',(SELECT CAST((SELECT COUNT(idPerfil)
FROM perfil WHERE idPerfil NOT LIKE 'Z%') AS int)+1))
WHERE idPerfil='Z';
GO

--JWT
SELECT LEN('AB90CE90-DD2D-4DA0-AD8D-8FED0920A96D');



ALTER table Perfil
ALTER COLUMN foto varchar(800) NOT NULL

DELETE FROM Perfil WHERE idPerfil='PE3'

UPDATE Usuario SET idMembresia = 'M2' WHERE idUsuario = 'U1'

select * from Usuario

select * from Serie

