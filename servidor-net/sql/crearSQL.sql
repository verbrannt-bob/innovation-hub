USE master
GO

DROP DATABASE IF EXISTS DBInnovationHub
GO

CREATE DATABASE DBInnovationHub
GO

USE DBInnovationHub
GO

CREATE TABLE Competencia(
	CompetenciaId INT IDENTITY(1,1) PRIMARY KEY,
	Nombre VARCHAR(100) NOT NULL
)

CREATE TABLE Interes(
	InteresId INT IDENTITY(1,1) PRIMARY KEY,
	Nombre VARCHAR(100) NOT NULL
)

CREATE TABLE Disponibilidad(
	DisponibilidadId INT IDENTITY(1,1) PRIMARY KEY,
	Nombre VARCHAR(50) NOT NULL,
	Detalles VARCHAR(100) NOT NULL
)

CREATE TABLE Usuario(
	UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
	Email VARCHAR(50) NOT NULL UNIQUE,
	Nombre VARCHAR(50) NOT NULL,
	Apellido1 VARCHAR(50) NOT NULL,
	Apellido2 VARCHAR(50),
	ClaveHash VARCHAR(255) NOT NULL,
	Tipo VARCHAR(20) NOT NULL,
	Carrera VARCHAR(50) NOT NULL,
	FechaRegistro DATE NOT NULL,
	Estado VARCHAR(20) NOT NULL,
	DisponibilidadId INT NOT NULL,
	DisponibilidadDetalles VARCHAR(100),
	Descripcion VARCHAR(255) NOT NULL
)

ALTER TABLE Usuario
ADD CONSTRAINT FK_UsuarioDisponibilidadId FOREIGN KEY(DisponibilidadId) REFERENCES Disponibilidad(DisponibilidadId),
	CONSTRAINT CK_UsuarioTipo CHECK(Tipo IN ('Estudiante', 'Docente', 'Administrativo')),
	CONSTRAINT CK_UsuarioEstado CHECK(Estado IN ('Activa', 'Inactiva'))

CREATE TABLE UsuarioCompetencia(
	UsuarioId INT NOT NULL,
	CompetenciaId INT NOT NULL,
	Nivel VARCHAR(50) NOT NULL,
	PRIMARY KEY (UsuarioId, CompetenciaId)
)

ALTER TABLE UsuarioCompetencia
ADD CONSTRAINT FK_UsuarioCompetenciaUsuarioId FOREIGN KEY(UsuarioId) REFERENCES Usuario(UsuarioId),
	CONSTRAINT FK_UsuarioCompetenciaCompetenciaId FOREIGN KEY(CompetenciaId) REFERENCES Competencia(CompetenciaId),
	CONSTRAINT CK_UsuarioCompetenciaNivel CHECK(Nivel IN ('Básico', 'Intermedio', 'Avanzado'))

CREATE TABLE UsuarioInteres(
	UsuarioId INT NOT NULL,
	InteresId INT NOT NULL,
	PRIMARY KEY (UsuarioId, InteresId)
)

ALTER TABLE UsuarioInteres
ADD CONSTRAINT FK_UsuarioInteresUsuarioId FOREIGN KEY(UsuarioId) REFERENCES Usuario(UsuarioId),
	CONSTRAINT FK_UsuarioInteresInteresId FOREIGN KEY(InteresId) REFERENCES Interes(InteresId)

CREATE TABLE Iniciativa(
	IniciativaId INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
	Titulo VARCHAR(50) NOT NULL,
	Tipo VARCHAR(20) NOT NULL,
	Resumen VARCHAR(512) NOT NULL,
	Descripcion VARCHAR(1024) NOT NULL,
	Problema VARCHAR(512) NOT NULL,
	Beneficiados VARCHAR(512) NOT NULL,
	Categoria VARCHAR(50) NOT NULL,
	CantidadIntegrantes INT NOT NULL,
	Visibilidad VARCHAR(50) NOT NULL,
	Estado VARCHAR(50) NOT NULL,
	PropietarioId INT NOT NULL,
	FechaCreacion DATE NOT NULL,
	FechaUltimaModificacion DATE NOT NULL
)

ALTER TABLE Iniciativa
ADD CONSTRAINT FK_IniciativaPropietarioId FOREIGN KEY(PropietarioId) REFERENCES Usuario(UsuarioId),
	CONSTRAINT CK_IniciativaTipo CHECK(Tipo IN ('Idea', 'Reto', 'Necesidad')),
	CONSTRAINT CK_IniciativaCategoria CHECK(Categoria IN ('Tecnología', 'Educación', 'Sostenibilidad', 'Impacto Social', 'Negocios y emprendimiento', 'Salud y bienestar', 'Cultura y creatividad', 'Otro')),
	CONSTRAINT CK_IniciativaVisibilidad CHECK(Visibilidad IN ('Pública', 'Institucional', 'Restringida', 'Privada')),
	CONSTRAINT CK_IniciativaEstado CHECK(Estado IN ('Borrador', 'Publicada', 'En formación de equipo', 'Convertida de proyecto', 'Archivada'))

CREATE TABLE IniciativaCompetencia (
	IniciativaId INT NOT NULL,
	CompetenciaId INT NOT NULL,
	PRIMARY KEY (IniciativaId, CompetenciaId)
)

ALTER TABLE IniciativaCompetencia
ADD CONSTRAINT FK_IniciativaCompetenciaIniciativaId FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId),
	CONSTRAINT FK_IniciativaCompetenciaCompetenciaId FOREIGN KEY(CompetenciaId) REFERENCES Competencia(CompetenciaId)

CREATE TABLE IniciativaMiembro(
	IniciativaId INT NOT NULL,
	MiembroId INT NOT NULL,
	PRIMARY KEY (IniciativaId, MiembroId)
)

ALTER TABLE IniciativaMiembro
ADD CONSTRAINT FK_IniciativaMiembroIniciativaId FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId),
	CONSTRAINT FK_IniciativaMiembroMiembroId FOREIGN KEY(MiembroId) REFERENCES Usuario(UsuarioId)

CREATE TABLE Etiqueta(
	EtiquetaId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	IniciativaId INT NOT NULL,
	Nombre VARCHAR(25) NOT NULL
)

ALTER TABLE Etiqueta
ADD CONSTRAINT FK_EtiquetaIniciativaId FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId)

CREATE TABLE Solicitud(
	SolicitudId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	UsuarioId INT NOT NULL,
	IniciativaId INT NOT NULL,
	CompetenciaId INT NOT NULL,
	DisponibilidadId INT NOT NULL,
	DetalleDisponibilidad VARCHAR(100),
	Mensaje VARCHAR(100) NOT NULL,
	Rol VARCHAR(50) NOT NULL,
	FechaSolicitud DATE NOT NULL,
	Estado VARCHAR(50) NOT NULL
)

ALTER TABLE Solicitud
ADD CONSTRAINT FK_SolicitudUsuarioId FOREIGN KEY(UsuarioId) REFERENCES Usuario(UsuarioId),
	CONSTRAINT FK_SolicitudIniciativaId FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId),
	CONSTRAINT FK_SolicitudCompetenciaId FOREIGN KEY(CompetenciaId) REFERENCES Competencia(CompetenciaId),
	CONSTRAINT FK_SolicitudDisponibilidadId FOREIGN KEY(DisponibilidadId) REFERENCES Disponibilidad(DisponibilidadId),
	CONSTRAINT CK_SolicitudEstado CHECK(Estado IN ('Pendiente', 'Aceptada', 'Rechazada', 'Cancelada'))

CREATE TABLE Tecnologia(
	TecnologiaId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	Nombre VARCHAR(50) NOT NULL
)

CREATE TABLE Proyecto(
	ProyectoId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	Titulo VARCHAR(50) NOT NULL,
	Objetivo VARCHAR(255) NOT NULL,
	Descripcion VARCHAR(1024) NOT NULL,
	FechaInicio DATE NOT NULL,
	FechaFinal DATE, 
	FechaCreacion DATE NOT NULL,
	Estado VARCHAR(50) NOT NULL,
	IniciativaId INT NOT NULL,
	PropietarioId INT NOT NULL
)

ALTER TABLE Proyecto
ADD CONSTRAINT FK_ProyectoIniciativaId FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId),
	CONSTRAINT FK_ProyectoPropietarioId FOREIGN KEY(PropietarioId) REFERENCES Usuario(UsuarioId),
	CONSTRAINT CK_ProyectoEstado CHECK(Estado IN ('Planificación', 'En desarrollo', 'Pausado', 'Finalizado', 'Archivado'))

CREATE TABLE ProyectoTecnologia(
	ProyectoId INT NOT NULL,
	TecnologiaId INT NOT NULL,
	PRIMARY KEY (ProyectoId, TecnologiaId)
)

ALTER TABLE ProyectoTecnologia
ADD CONSTRAINT FK_ProyectoTecnologiaProyectoId FOREIGN KEY(ProyectoId) REFERENCES Proyecto(ProyectoId),
	CONSTRAINT FK_ProyectoTecnologiaTecnologiaId FOREIGN KEY(TecnologiaId) REFERENCES Tecnologia(TecnologiaId)