USE DBInnovationHub;
GO

-- =============================================
-- NIVEL 1: Catálogos base
-- =============================================
INSERT INTO Competencia (nombre) VALUES
('Diseño de Pruebas'),
('Desarrollo de APIs'),
('Programación Web'),
('Electrónica e IoT'),
('Gestión de Proyectos');

INSERT INTO Interes (nombre) VALUES
('Sostenibilidad'),
('Desarrollo Web'),
('Inteligencia Artificial');

INSERT INTO Disponibilidad (nombre, detalles) VALUES
('Parcial', 'De 5 a 10 horas por semana'),
('Medio Tiempo', 'De 15 a 20 horas por semana'),
('Tiempo Completo', 'Más de 30 horas por semana');

INSERT INTO Tecnologia (nombre) VALUES
('LoRaWAN'),
('Node.js'),
('React');

-- =============================================
-- NIVEL 2: Usuario
-- =============================================
INSERT INTO Usuario (email, nombre, apellido1, apellido2, password, tipo, carrera, fechaRegistro, estado, idDisponibilidad, disponibilidadDetalles, descripcion) VALUES
('rgonzalezca@ucenfotec.ac.cr', 'Roberto', 'González', 'Castillo', 'hash_pass_1', 'Estudiante', 'BISOFT', '2026-11-09', 'Activa', 1, 'Lunes a viernes por las tardes', 'Estudiante enfocado en desarrollo web y calidad de software'),
('mrodriguez@ucenfotec.ac.cr', 'María', 'Rodríguez', 'Vargas', 'hash_pass_2', 'Docente', 'Ingeniería del Software', '2026-11-10', 'Activa', 2, 'Martes y jueves en la mañana', 'Docente investigadora en sistemas embebidos e IoT'),
('csolis@ucenfotec.ac.cr', 'Carlos', 'Solís', NULL, 'hash_pass_3', 'Administrativo', 'Gestión de Innovación', '2026-11-11', 'Activa', 3, 'Horario de oficina', 'Coordinador de incubación de proyectos institucionales');

-- =============================================
-- NIVEL 3: UsuarioCompetencia, UsuarioInteres, Iniciativa
-- =============================================
INSERT INTO UsuarioCompetencia (idUsuario, idCompetencia, nivel) VALUES
(1, 2, 'Básico'),
(1, 1, 'Intermedio'),
(1, 3, 'Avanzado'),
(2, 4, 'Avanzado'),
(3, 5, 'Avanzado');

INSERT INTO UsuarioInteres (idUsuario, idInteres) VALUES
(1, 2),
(2, 1),
(3, 3);

INSERT INTO Iniciativa (titulo, resumen, descripcion, problema, beneficiados, categoria, cantidadIntegrantes, visibilidad, estado, idPropietario, fechaCreacion, fechaUltimaModificacion) VALUES
('EcoRuta IoT', 'Monitoreo de recolección de residuos con IoT', 'Prototipos de sensores ultrasónicos solares conectados por LoRaWAN para optimizar rutas municipales.', 'Rutas fijas sin conocer el nivel de llenado generan gasto excesivo de combustible.', 'Municipalidades y ciudadanos urbanos', 'Sostenibilidad', 3, 'Institucional', 'Convertida de proyecto', 2, '2026-11-13', '2026-11-15'),
('TutorIA Académica', 'Asistente virtual para tutorías universitarias', 'Plataforma web con modelos de lenguaje para resolver dudas frecuentes de cursos introductorios.', 'Alta demanda de consultas fuera de horario de atención docente.', 'Estudiantes de primer ingreso', 'Educación', 4, 'Pública', 'En formación de equipo', 1, '2026-11-14', '2026-11-14'),
('Portal Interno de Métricas', 'Tablero de control para gestión de innovación', 'Sistema privado para dar seguimiento a indicadores clave de los proyectos incubados.', 'Dispersión de reportes en hojas de cálculo manuales.', 'Dirección de Innovación', 'Negocios y emprendimiento', 2, 'Privada', 'Borrador', 3, '2026-11-16', '2026-11-16');

-- =============================================
-- NIVEL 4: IniciativaCompetencia, IniciativaMiembro, Etiqueta, Solicitud, Proyecto
-- =============================================
INSERT INTO IniciativaCompetencia (idIniciativa, idCompetencia) VALUES
(1, 4),
(1, 3),
(2, 2),
(2, 1),
(3, 5);

INSERT INTO IniciativaMiembro (idIniciativa, idMiembro) VALUES
(1, 2),
(1, 1),
(2, 1),
(3, 3);

INSERT INTO Etiqueta (idIniciativa, nombre) VALUES
(1, 'IoT'),
(1, 'Sostenibilidad'),
(2, 'IA');

INSERT INTO Solicitud (idUsuario, idIniciativa, idCompetencia, idDisponibilidad, detalleDisponibilidad, mensaje, rol, fechaSolicitud, estado) VALUES
(1, 1, 3, 1, 'Disponible 8h semanales', 'Me interesa apoyar en el panel web de visualización de rutas.', 'Desarrollador Frontend', '2026-11-13', 'Aceptada'),
(3, 2, 5, 1, 'Disponible viernes por la tarde', 'Puedo colaborar organizando el cronograma y alcance del MVP.', 'Líder de Proyecto', '2026-11-15', 'Pendiente');

-- Nota: Se respeta el nombre de columna 'idIniciatiava' definido en el DDL original
INSERT INTO Proyecto (titulo, objetivo, descripcion, fechaInicio, fechaFinal, fechaCreacion, estado, idIniciatiava, idPropietario) VALUES
('EcoRuta Fase Piloto', 'Desplegar 10 sensores funcionales en ruta piloto', 'Desarrollo del firmware LoRaWAN, backend de telemetría y dashboard web de rutas óptimas.', '2026-11-18', NULL, '2026-11-15', 'En desarrollo', 1, 2);

-- =============================================
-- NIVEL 5: ProyectoTecnologia
-- =============================================
INSERT INTO ProyectoTecnologia (idProyecto, idTecnologia) VALUES
(1, 1),
(1, 2),
(1, 3);
GO