USE DBInnovationHub
GO

-- 1. Disponibilidad (con opción 'Otro' en el ID 5)
INSERT INTO Disponibilidad (Nombre, Detalles) VALUES
('Tiempo completo', 'De 30 a 40 horas semanales'),
('Medio tiempo', 'De 15 a 20 horas semanales'),
('Fines de semana', 'Sábados y domingos'),
('Por horas', 'De 5 a 10 horas semanales flexibles'),
('Otro', 'Disponibilidad personalizada especificada por el usuario');

-- 2. Competencia (Nombre VARCHAR(100))
INSERT INTO Competencia (Nombre) VALUES
('C# / .NET'),
('React / TypeScript'),
('SQL Server'),
('Diseño UX/UI'),
('Gestión de Proyectos'),
('Python / Machine Learning'),
('Marketing Digital'),
('Análisis de Datos');

-- 3. Interes (Nombre VARCHAR(100))
INSERT INTO Interes (Nombre) VALUES
('Inteligencia Artificial'),
('Sostenibilidad y Medio Ambiente'),
('Educación Digital'),
('Salud y Bienestar'),
('Fintech'),
('Ciudades Inteligentes'),
('Emprendimiento Social');

-- 4. Usuario (DisponibilidadDetalles solo cuando DisponibilidadId = 5 'Otro')
-- Contraseña de desarrollo para todos estos usuarios: Password123!
INSERT INTO Usuario (
    Email, Nombre, Apellido1, Apellido2, ClaveHash, Tipo, Carrera,
    FechaRegistro, Estado, DisponibilidadId, DisponibilidadDetalles, Descripcion
) VALUES
(
    'asolis@ucenfotec.ac.cr', 'Ana', 'Solís', 'Méndez',
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Estudiante', 'Ingeniería en Software',
    '2026-01-15', 'Activa', 2, NULL,
    'Desarrolladora backend apasionada por arquitecturas limpias y soluciones con impacto social.'
),
(
    'cvargas@ucenfotec.ac.cr', 'Carlos', 'Vargas', 'Rojas',
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Docente', 'Ciencias de la Computación',
    '2026-01-20', 'Activa', 5, 'Reuniones virtuales martes y jueves de 6:00 PM a 8:00 PM',
    'Profesor e investigador enfocado en inteligencia artificial aplicada y mentoría de proyectos.'
),
(
    'lfernandez@ucenfotec.ac.cr', 'Lucía', 'Fernández', NULL,
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Estudiante', 'Diseño Gráfico y Digital',
    '2026-02-02', 'Activa', 2, NULL,
    'Diseñadora de experiencia de usuario con enfoque en accesibilidad e interfaces móviles.'
),
(
    'dmora@ucenfotec.ac.cr', 'Diego', 'Mora', 'Castro',
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Administrativo', 'Administración de Empresas',
    '2026-02-10', 'Activa', 3, NULL,
    'Especialista en validación de modelos de negocio, finanzas y estrategia comercial.'
),
(
    'vchaves@ucenfotec.ac.cr', 'Valeria', 'Chaves', 'Gómez',
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Estudiante', 'Ingeniería Industrial',
    '2026-02-18', 'Activa', 1, NULL,
    'Enfocada en optimización de procesos, sostenibilidad y analítica de datos.'
),
(
    'jperez@ucenfotec.ac.cr', 'Jorge', 'Pérez', 'León',
    'AQAAAAIAAYagAAAAEFtuGpswn8G9Pg3io2CdYmwK7Ye8Vf3fgAzrBvn8IPvCitS3tZh1594esN0h5qFKEw==', 'Estudiante', 'Ingeniería Civil',
    '2026-01-10', 'Inactiva', 4, NULL,
    'Cuenta pausada temporalmente por intercambio académico.'
)

-- 5. UsuarioCompetencia (Nivel IN ('Básico', 'Intermedio', 'Avanzado'))
INSERT INTO UsuarioCompetencia (UsuarioId, CompetenciaId, Nivel) VALUES
(1, 1, 'Avanzado'),
(1, 3, 'Intermedio'),
(2, 6, 'Avanzado'),
(2, 8, 'Avanzado'),
(3, 4, 'Avanzado'),
(3, 2, 'Básico'),
(4, 5, 'Avanzado'),
(4, 7, 'Intermedio'),
(5, 8, 'Intermedio'),
(5, 5, 'Básico');

-- 6. UsuarioInteres
INSERT INTO UsuarioInteres (UsuarioId, InteresId) VALUES
(1, 3), (1, 6),
(2, 1), (2, 4),
(3, 3), (3, 7),
(4, 5), (4, 7),
(5, 2), (5, 6);

-- 7. Iniciativa (Estado IN ('Borrador', 'Publicada', 'En formación de equipo', 'Convertida de proyecto', 'Archivada'))
INSERT INTO Iniciativa (
    Titulo, Tipo, Resumen, Descripcion, Problema, Beneficiados, Categoria,
    CantidadIntegrantes, Visibilidad, Estado, PropietarioId,
    FechaCreacion, FechaUltimaModificacion
) VALUES
(
    'EcoRuta Campus',
    'Idea',
    'Plataforma de carpooling y movilidad sostenible para estudiantes universitarios.',
    'Aplicación web y móvil que conecta estudiantes que viajan desde zonas cercanas hacia el campus universitario para compartir transporte, reducir emisiones de CO2 y ahorrar costos de traslado.',
    'Alta congestión vehicular, falta de parqueos y alto costo de transporte diario para estudiantes.',
    'Estudiantes, docentes y personal administrativo de universidades en la GAM.',
    'Sostenibilidad',
    4, 'Pública', 'En formación de equipo', 1,
    '2026-03-01', '2026-03-05'
),
(
    'TutorIA Académica',
    'Reto',
    'Asistente inteligente de tutorías personalizadas para cursos de programación.',
    'Sistema basado en procesamiento de lenguaje natural que guía a estudiantes de primer ingreso en la resolución paso a paso de ejercicios de lógica y algoritmos sin darles la respuesta directa.',
    'Alta tasa de deserción y reprobación en los primeros cursos de programación por falta de acompañamiento personalizado.',
    'Estudiantes de primer año de carreras STEM y docentes de cursos introductorios.',
    'Educación',
    5, 'Institucional', 'Publicada', 2,
    '2026-03-10', '2026-03-12'
),
(
    'Finanzas Claras PYME',
    'Idea',
    'Herramienta de flujo de caja y proyección financiera para microemprendedores.',
    'Tablero visual simplificado para que pequeños comercios registren ventas, gastos fijos y reciban alertas tempranas de liquidez sin necesitar conocimientos contables avanzados.',
    'Más del 60% de los microemprendimientos fracasan en sus primeros dos años por desorden en su flujo de caja.',
    'Emprendedores locales, ferias del agricultor y pequeños comercios familiares.',
    'Negocios y emprendimiento',
    3, 'Pública', 'Publicada', 4,
    '2026-03-15', '2026-03-15'
),
(
    'Red Verde Comunitaria',
    'Necesidad',
    'Mapa colaborativo de puntos de reciclaje y compostaje municipal.',
    'Directorio geolocalizado con horarios de recolección, tipos de residuos aceptados y sistema de recompensas vecinales para incentivar el reciclaje.',
    'Desconocimiento de los puntos activos de acopio y baja tasa de separación de residuos valorizables.',
    'Municipalidades, centros de acopio y familias de comunidades urbanas.',
    'Impacto Social',
    4, 'Privada', 'Borrador', 5,
    '2026-03-20', '2026-03-20'
);

-- 8. IniciativaMiembro (Columna MiembroId)
INSERT INTO IniciativaMiembro (IniciativaId, MiembroId) VALUES
(1, 1),
(1, 3),
(2, 2),
(3, 4),
(4, 5);

-- 9. IniciativaCompetencia
INSERT INTO IniciativaCompetencia (IniciativaId, CompetenciaId) VALUES
(1, 1), (1, 2), (1, 4),
(2, 6), (2, 1), (2, 3),
(3, 5), (3, 8), (3, 2),
(4, 7), (4, 4);

-- 10. Etiqueta (Nombre VARCHAR(25))
INSERT INTO Etiqueta (IniciativaId, Nombre) VALUES
(1, 'Movilidad'),
(1, 'Carpooling'),
(1, 'CeroEmisiones'),
(2, 'EdTech'),
(2, 'IA'),
(3, 'Fintech'),
(3, 'PYMES'),
(4, 'Reciclaje');

-- 11. Solicitud (Estado IN ('Pendiente', 'Aceptada', 'Rechazada', 'Cancelada'))
INSERT INTO Solicitud (
    UsuarioId, IniciativaId, CompetenciaId, DisponibilidadId,
    DetalleDisponibilidad, Mensaje, Rol, FechaSolicitud, Estado
) VALUES
(
    3, 1, 4, 2,
    '15 horas semanales para prototipos en Figma',
    'Me encanta la idea de EcoRuta y quiero encargarme de la experiencia de usuario.',
    'Diseñadora UX/UI',
    '2026-03-02', 'Aceptada'
),
(
    4, 1, 5, 3,
    'Sábados y reuniones ejecutivas entre semana',
    'Puedo ayudar a estructurar las alianzas y el modelo de sostenibilidad.',
    'Líder de Estrategia',
    '2026-03-06', 'Pendiente'
),
(
    1, 2, 1, 2,
    'Tardes libres después de las 4:00 PM',
    'Tengo experiencia en .NET y me gustaría construir el backend de la plataforma.',
    'Desarrolladora Backend',
    '2026-03-13', 'Pendiente'
),
(
    5, 3, 8, 1,
    'Tiempo completo durante este semestre',
    'Me gustaría apoyar en la parte operativa y levantamiento de requerimientos.',
    'Analista de Procesos',
    '2026-03-16', 'Rechazada'
),
(
    3, 2, 4, 4,
    'Solo fines de semana',
    'Puedo apoyar con el diseño visual de la interfaz del estudiante.',
    'Diseñadora UI',
    '2026-03-14', 'Cancelada'
);