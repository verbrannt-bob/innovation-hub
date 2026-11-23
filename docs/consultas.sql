-- ============================================================================
-- 1. JOIN entre dos tablas relacionadas 1 a muchos (1:N)
-- Qué hace: Obtiene el título, visibilidad y estado de todas las iniciativas
--           junto con el nombre completo y tipo del usuario propietario.
-- Resultado esperado con los datos de prueba (3 filas):
--   - 'EcoRuta IoT' | 'Institucional' | 'Convertida de proyecto' | 'María Rodríguez' | 'Docente'
--   - 'TutorIA Académica' | 'Pública' | 'En formación de equipo' | 'Roberto González' | 'Estudiante'
--   - 'Portal Interno de Métricas' | 'Privada' | 'Borrador' | 'Carlos Solís' | 'Administrativo'
-- ============================================================================
SELECT 
    i.idIniciativa,
    i.titulo AS iniciativa,
    i.visibilidad,
    i.estado,
    CONCAT(u.nombre, ' ', u.apellido1) AS propietario,
    u.tipo AS tipoPropietario
FROM Iniciativa i
INNER JOIN Usuario u ON i.idPropietario = u.idUsuario;
GO

-- ============================================================================
-- 2. JOIN que recorre una relación muchos a muchos (N:M)
-- Qué hace: Lista cada iniciativa junto con las competencias técnicas o de gestión
--           que requiere, atravesando la tabla puente IniciativaCompetencia.
-- Resultado esperado con los datos de prueba (5 filas):
--   - 'EcoRuta IoT' -> 'Electrónica e IoT'
--   - 'EcoRuta IoT' -> 'Programación Web'
--   - 'TutorIA Académica' -> 'Desarrollo de APIs'
--   - 'TutorIA Académica' -> 'Diseño de Pruebas'
--   - 'Portal Interno de Métricas' -> 'Gestión de Proyectos'
-- ============================================================================
SELECT 
    i.titulo AS iniciativa,
    c.nombre AS competenciaRequerida
FROM Iniciativa i
INNER JOIN IniciativaCompetencia ic ON i.idIniciativa = ic.idIniciativa
INNER JOIN Competencia c ON ic.idCompetencia = c.idCompetencia
ORDER BY i.idIniciativa, c.idCompetencia;
GO

-- ============================================================================
-- 3. Conteo con GROUP BY (y LEFT JOIN para incluir iniciativas sin solicitudes)
-- Qué hace: Cuenta cuántas solicitudes de participación ha recibido cada
--           iniciativa registrada en la plataforma.
-- Resultado esperado con los datos de prueba (3 filas):
--   - 'EcoRuta IoT': 1 solicitud (idSolicitud = 1)
--   - 'TutorIA Académica': 1 solicitud (idSolicitud = 2)
--   - 'Portal Interno de Métricas': 0 solicitudes
-- ============================================================================
SELECT 
    i.idIniciativa,
    i.titulo AS iniciativa,
    COUNT(s.idSolicitud) AS totalSolicitudes
FROM Iniciativa i
LEFT JOIN Solicitud s ON i.idIniciativa = s.idIniciativa
GROUP BY i.idIniciativa, i.titulo
ORDER BY totalSolicitudes DESC, i.idIniciativa ASC;
GO

-- ============================================================================
-- 4A. UPDATE con cláusula WHERE
-- Qué hace: Actualiza el estado de la solicitud pendiente (idSolicitud = 2)
--           hecha por Carlos Solís para 'TutorIA Académica' a 'Aceptada'.
-- Resultado esperado con los datos de prueba:
--   - (1 row affected). El registro con idSolicitud = 2 cambia su columna
--     'estado' de 'Pendiente' a 'Aceptada'.
-- ============================================================================
UPDATE Solicitud
SET estado = 'Aceptada'
WHERE idSolicitud = 2 
  AND estado = 'Pendiente';
GO

-- ============================================================================
-- 4B. DELETE con cláusula WHERE
-- Qué hace: Elimina la etiqueta 'IA' (idEtiqueta = 3) asociada a la iniciativa
--           'TutorIA Académica' (idIniciativa = 2).
-- Resultado esperado con los datos de prueba:
--   - (1 row affected). Se elimina únicamente la fila con idEtiqueta = 3 en
--     la tabla Etiqueta, conservando las etiquetas 1 ('IoT') y 2 ('Sostenibilidad').
-- ============================================================================
DELETE FROM Etiqueta
WHERE idEtiqueta = 3 
  AND idIniciativa = 2;
GO

-- ============================================================================
-- 5. INSERT que la base de datos debe rechazar por llave o restricción
-- Qué hace: Intenta insertar un nuevo usuario con un correo electrónico duplicado
--           y un valor de 'tipo' fuera del catálogo permitido.
-- Por qué lo rechaza el motor SQL:
--   1. Violación de restricción UNIQUE (UQ__Usuario__...): El correo
--      'rgonzalezca@ucenfotec.ac.cr' ya pertenece al usuario con idUsuario = 1.
--   2. Violación de restricción CHECK (CK_UsuarioTipo): El valor 'Externo' no
--      está permitido; solo se aceptan ('Estudiante', 'Docente', 'Administrativo').
--   (Nota: Si se intentara insertar con idDisponibilidad = 99, también fallaría
--   por la llave foránea FK_UsuarioIdDisponibilidad).
-- ============================================================================
INSERT INTO Usuario (
    email, nombre, apellido1, apellido2, password, tipo, carrera, 
    fechaRegistro, estado, idDisponibilidad, disponibilidadDetalles, descripcion
) VALUES (
    'rgonzalezca@ucenfotec.ac.cr', 'Ana', 'Mora', 'Paz', 'hash_pass_4', 
    'Externo', 'Diseño Industrial', '2026-11-22', 'Activa', 1, 
    'Fines de semana', 'Usuario de prueba que viola restricciones UNIQUE y CHECK'
);
GO