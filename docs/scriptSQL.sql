USE master
GO

CREATE DATABASE DBInnovationHub
GO

USE DBInnovationHub
GO

CREATE TABLE Competencia(
	idCompetencia INT IDENTITY(1,1) PRIMARY KEY,
	nombre VARCHAR(100) NOT NULL
)

CREATE TABLE Interes(
	idInteres INT IDENTITY(1,1) PRIMARY KEY,
	nombre VARCHAR(100) NOT NULL
)

CREATE TABLE Disponibilidad(
	idDisponibilidad INT IDENTITY(1,1) PRIMARY KEY,
	nombre VARCHAR(50) NOT NULL,
	detalles VARCHAR(100) NOT NULL
)

CREATE TABLE Usuario(
	idUsuario INT IDENTITY(1,1) PRIMARY KEY,
	email VARCHAR(50) NOT NULL UNIQUE,
	nombre VARCHAR(50) NOT NULL,
	apellido1 VARCHAR(50) NOT NULL,
	apellido2 VARCHAR(50),
	password VARCHAR(50) NOT NULL,
	tipo VARCHAR(20) NOT NULL,
	carrera VARCHAR(50) NOT NULL,
	fechaRegistro DATE NOT NULL,
	estado VARCHAR(20) NOT NULL,
	idDisponibilidad INT NOT NULL,
	disponibilidadDetalles VARCHAR(100),
	descripcion VARCHAR(255) NOT NULL
)

ALTER TABLE Usuario
ADD CONSTRAINT FK_UsuarioIdDisponibilidad FOREIGN KEY(idDisponibilidad) REFERENCES Disponibilidad(idDisponibilidad),
	CONSTRAINT CK_UsuarioTipo CHECK(tipo IN ('Estudiante', 'Docente', 'Administrativo')),
	CONSTRAINT CK_UsuarioEstado CHECK(estado IN ('Activa', 'Inactiva'))

CREATE TABLE UsuarioCompetencia(
	idUsuario INT NOT NULL,
	idCompetencia INT NOT NULL,
	nivel VARCHAR(50) NOT NULL
)

ALTER TABLE UsuarioCompetencia
ADD CONSTRAINT FK_UsuarioCompetenciaIdUsuario FOREIGN KEY(idUsuario) REFERENCES Usuario(idUsuario),
	CONSTRAINT FK_UsuarioCompetenciaIdCompetencia FOREIGN KEY(idCompetencia) REFERENCES Competencia(idCompetencia),
	CONSTRAINT CK_UsuarioCompetenciaNivel CHECK(nivel IN ('Básico', 'Intermedio', 'Avanzado'))

CREATE TABLE UsuarioInteres(
	idUsuario INT NOT NULL,
	idInteres INT NOT NULL
)

ALTER TABLE UsuarioInteres
ADD CONSTRAINT FK_UsuarioInteresIdUsuario FOREIGN KEY(idUsuario) REFERENCES Usuario(idUsuario),
	CONSTRAINT FK_UsuarioInteresIdInteres FOREIGN KEY(idInteres) REFERENCES Interes(idInteres)

CREATE TABLE Iniciativa(
	idIniciativa INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
	titulo VARCHAR(50) NOT NULL,
	resumen VARCHAR(512) NOT NULL,
	descripcion VARCHAR(1024) NOT NULL,
	problema VARCHAR(512) NOT NULL,
	beneficiados VARCHAR(512) NOT NULL,
	categoria VARCHAR(50) NOT NULL,
	cantidadIntegrantes INT NOT NULL,
	visibilidad VARCHAR(50) NOT NULL,
	estado VARCHAR(50) NOT NULL,
	idPropietario INT NOT NULL,
	fechaCreacion DATE NOT NULL,
	fechaUltimaModificacion DATE NOT NULL
)

ALTER TABLE Iniciativa
ADD CONSTRAINT FK_IniciativaIdPropietario FOREIGN KEY(idPropietario) REFERENCES Usuario(idUsuario),
	CONSTRAINT CK_IniciativaCategoria CHECK(categoria IN ('Tecnología', 'Educación', 'Sostenibilidad', 'Impacto Social', 'Negocios y emprendimiento', 'Salud y bienestar', 'Cultura y creatividad' ,'Otro')),
	CONSTRAINT CK_IniciativaVisibilidad CHECK(visibilidad IN ('Pública', 'Institucional', 'Restringida', 'Privada')),
	CONSTRAINT CK_IniciativaEstado CHECK(estado IN ('Borrador', 'Publicada', 'En formación de equipo', 'Convertida de proyecto', 'Archivada'))

CREATE TABLE IniciativaCompetencia (
	idIniciativa INT NOT NULL,
	idCompetencia INT NOT NULL
)

ALTER TABLE IniciativaCompetencia
ADD CONSTRAINT FK_IniciativaCompetenciaIdIniciativa FOREIGN KEY(idIniciativa) REFERENCES Iniciativa(idIniciativa),
	CONSTRAINT FK_IniciativaCompetenciaIdCompetencia FOREIGN KEY(idCompetencia) REFERENCES Competencia(idCompetencia)

CREATE TABLE IniciativaMiembro(
	idIniciativa INT NOT NULL,
	idMiembro INT NOT NULL
)

ALTER TABLE IniciativaMiembro
ADD CONSTRAINT FK_IniciativaMiembroIdIniciativa FOREIGN KEY(idIniciativa) REFERENCES Iniciativa(idIniciativa),
	CONSTRAINT FK_IniciativaMiembroIdMiembro FOREIGN KEY(idMiembro) REFERENCES Usuario(idUsuario)

CREATE TABLE Etiqueta(
	idEtiqueta INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	idIniciativa INT NOT NULL,
	nombre VARCHAR(25) NOT NULL
)

ALTER TABLE Etiqueta
ADD CONSTRAINT FK_EtiquetaIdIniciativa FOREIGN KEY(idIniciativa) REFERENCES Iniciativa(idIniciativa)

CREATE TABLE Solicitud(
	idSolicitud INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	idUsuario INT NOT NULL,
	idIniciativa INT NOT NULL,
	idCompetencia INT NOT NULL,
	idDisponibilidad INT NOT NULL,
	detalleDisponibilidad VARCHAR(100),
	mensaje VARCHAR(100) NOT NULL,
	rol VARCHAR(50) NOT NULL,
	fechaSolicitud DATE NOT NULL,
	estado VARCHAR(50) NOT NULL
)

ALTER TABLE Solicitud
ADD CONSTRAINT FK_SolicitudIdUsuario FOREIGN KEY(idUsuario) REFERENCES Usuario(idUsuario),
	CONSTRAINT FK_SolicitudIdIniciativa FOREIGN KEY(idIniciativa) REFERENCES Iniciativa(idIniciativa),
	CONSTRAINT FK_SolicitudIdCompetencia FOREIGN KEY(idCompetencia) REFERENCES Competencia(idCompetencia),
	CONSTRAINT FK_SolicitudIdDisponibilidad FOREIGN KEY(idDisponibilidad) REFERENCES Disponibilidad(idDisponibilidad),
	CONSTRAINT CK_SolicitudEstado CHECK(estado IN ('Pendiente', 'Aceptada', 'Rechazada', 'Cancelada'))

CREATE TABLE Tecnologia(
	idTecnologia INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	nombre VARCHAR(50) NOT NULL, 
)

CREATE TABLE Proyecto(
	idProyecto INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	titulo VARCHAR(50) NOT NULL,
	objetivo VARCHAR(255) NOT NULL,
	descripcion VARCHAR(1024) NOT NULL,
	fechaInicio DATE NOT NULL,
	fechaFinal DATE, 
	fechaCreacion DATE NOT NULL,
	estado VARCHAR(50) NOT NULL,
	idIniciatiava INT NOT NULL,
	idPropietario INT NOT NULL
)

ALTER TABLE Proyecto
ADD CONSTRAINT FK_ProyectoIdIniciativa FOREIGN KEY(idIniciatiava) REFERENCES Iniciativa(idIniciativa),
	CONSTRAINT FK_ProyectoIdPropietario FOREIGN KEY(idPropietario) REFERENCES Usuario(idUsuario),
	CONSTRAINT CK_ProyectoEstado CHECK(estado IN ('Planificación', 'En desarrollo', 'Pausado', 'Finalizado', 'Archivado'))

CREATE TABLE ProyectoTecnologia(
	idProyecto INT NOT NULL,
	idTecnologia INT NOT NULL
)

ALTER TABLE ProyectoTecnologia
ADD CONSTRAINT FK_ProyectoTecnologiaIdProyecto FOREIGN KEY(idProyecto) REFERENCES Proyecto(idProyecto),
	CONSTRAINT FK_ProyectoTecnologiaIdTecnologia FOREIGN KEY(idTecnologia) REFERENCES Tecnologia(idTecnologia)