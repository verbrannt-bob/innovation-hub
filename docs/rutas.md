## 1. Ruta: `GET /api/initiatives/{id}`

Corresponde al método `buscar(id)` en `iniciativas.service.js`. Para reconstruir el documento completo que espera el frontend, el backend debe consultar la tabla principal y sus relaciones uno-a-muchos y muchos-a-muchos.

### 1.1. Tablas que necesita leer

* **`Iniciativa`**: Datos principales, propietario, visibilidad y estado.
* **`IniciativaCompetencia`**: Relación con las competencias requeridas (`competencias`).
* **`IniciativaMiembro`**: Relación con los usuarios integrantes del equipo (`miembros`).
* **`Etiqueta`**: Etiquetas asociadas a la iniciativa (`etiquetas`).
* **`Solicitud`**: Identificadores de las solicitudes vinculadas (`solicitudesIds`).

### 1.2. Consultas SQL para obtener los datos

Dado que una iniciativa tiene múltiples arreglos independientes (competencias, miembros, etiquetas, solicitudes), la estrategia recomendada para evitar productos cartesianos en SQL Server es ejecutar la consulta principal junto con las consultas de sus colecciones hijas (o un único bloque `SELECT` múltiple / `FOR JSON PATH` en el repositorio):

```sql
DECLARE @idIniciativa INT = 1;

-- 1. Datos principales de la iniciativa
SELECT 
    CAST(idIniciativa AS VARCHAR(50)) AS _id,
    titulo,
    'Idea' AS tipo, -- Valor por defecto/compatibilidad con el contrato actual de MongoDB
    resumen,
    descripcion,
    problema,
    beneficiados,
    categoria,
    cantidadIntegrantes,
    visibilidad,
    estado,
    CAST(idPropietario AS VARCHAR(50)) AS propietarioId,
    fechaCreacion,
    fechaUltimaModificacion
FROM Iniciativa
WHERE idIniciativa = @idIniciativa;

-- 2. Arreglo de IDs de competencias requeridas (competencias)
SELECT CAST(idCompetencia AS VARCHAR(50)) AS idCompetencia
FROM IniciativaCompetencia
WHERE idIniciativa = @idIniciativa;

-- 3. Arreglo de IDs de miembros del equipo (miembros)
SELECT CAST(idMiembro AS VARCHAR(50)) AS idMiembro
FROM IniciativaMiembro
WHERE idIniciativa = @idIniciativa;

-- 4. Arreglo de etiquetas (etiquetas)
SELECT nombre
FROM Etiqueta
WHERE idIniciativa = @idIniciativa;

-- 5. Arreglo de IDs de solicitudes asociadas (solicitudesIds)
SELECT CAST(idSolicitud AS VARCHAR(50)) AS idSolicitud
FROM Solicitud
WHERE idIniciativa = @idIniciativa;
```

### 1.3. Respuesta JSON esperada (Ejemplo con `id = 1`: *EcoRuta IoT*)

Siguiendo la estructura exacta que retorna `iniciativas.service.js` y serializando los identificadores como texto (`string`):

```json
{
  "_id": "1",
  "titulo": "EcoRuta IoT",
  "tipo": "Idea",
  "resumen": "Monitoreo de recolección de residuos con IoT",
  "descripcion": "Prototipos de sensores ultrasónicos solares conectados por LoRaWAN para optimizar rutas municipales.",
  "problema": "Rutas fijas sin conocer el nivel de llenado generan gasto excesivo de combustible.",
  "beneficiados": "Municipalidades y ciudadanos urbanos",
  "categoria": "Sostenibilidad",
  "competencias": [
    "4",
    "3"
  ],
  "cantidadIntegrantes": 3,
  "visibilidad": "Institucional",
  "etiquetas": [
    "IoT",
    "Sostenibilidad"
  ],
  "estado": "Convertida de proyecto",
  "propietarioId": "2",
  "miembros": [
    "2",
    "1"
  ],
  "fechaCreacion": "2026-11-13T00:00:00.000Z",
  "fechaUltimaModificacion": "2026-11-15T00:00:00.000Z",
  "solicitudesIds": [
    "1"
  ]
}
```

---

## 2. Ruta: `GET /api/usuarios/{id}`

Corresponde al método `buscar(id)` en `usuarios.service.js`. Debido a que en SQL Server la disponibilidad, las competencias y los intereses fueron normalizados en catálogos y tablas intermedias, el servidor debe ensamblar esta información para mantener el formato esperado por Express.

### 2.1. Tablas que necesita leer

* **`Usuario`**: Perfil base, credenciales, carrera y estado.
* **`Disponibilidad`**: Catálogo para reconstruir el texto descriptivo de `disponibilidad`.
* **`UsuarioCompetencia`** + **`Competencia`**: Relación N:M para armar el arreglo de objetos con `_id`, `nombre` y `nivel`.
* **`UsuarioInteres`** + **`Interes`**: Relación N:M para armar el arreglo de cadenas de texto (`intereses`).

### 2.2. Consultas SQL para obtener los datos

```sql
DECLARE @idUsuario INT = 1;

-- 1. Perfil principal del usuario y su disponibilidad normalizada
SELECT 
    CAST(u.idUsuario AS VARCHAR(50)) AS _id,
    u.nombre,
    u.apellido1,
    u.apellido2,
    u.email,
    u.password,
    u.tipo,
    u.carrera,
    u.fechaRegistro,
    u.estado,
    CASE 
        WHEN u.disponibilidadDetalles IS NOT NULL AND u.disponibilidadDetalles <> '' 
            THEN CONCAT(d.nombre, ' (', u.disponibilidadDetalles, ')')
        ELSE d.nombre
    END AS disponibilidad,
    u.descripcion
FROM Usuario u
INNER JOIN Disponibilidad d ON u.idDisponibilidad = d.idDisponibilidad
WHERE u.idUsuario = @idUsuario;

-- 2. Competencias embebidas del usuario (competencias)
SELECT 
    CAST(c.idCompetencia AS VARCHAR(50)) AS _id,
    c.nombre,
    uc.nivel
FROM UsuarioCompetencia uc
INNER JOIN Competencia c ON uc.idCompetencia = c.idCompetencia
WHERE uc.idUsuario = @idUsuario;

-- 3. Intereses del usuario (intereses)
SELECT i.nombre
FROM UsuarioInteres ui
INNER JOIN Interes i ON ui.idInteres = i.idInteres
WHERE ui.idUsuario = @idUsuario;
```

### 2.3. Respuesta JSON esperada (Ejemplo con `id = 1`: *Roberto González Castillo*)

Siguiendo la estructura exacta que retorna `usuarios.service.js` y serializando los identificadores como texto (`string`):

```json
{
  "_id": "1",
  "nombre": "Roberto",
  "apellido1": "González",
  "apellido2": "Castillo",
  "email": "rgonzalezca@ucenfotec.ac.cr",
  "password": "hash_pass_1",
  "tipo": "Estudiante",
  "carrera": "BISOFT",
  "fechaRegistro": "2026-11-09T00:00:00.000Z",
  "estado": "Activa",
  "disponibilidad": "Parcial (Lunes a viernes por las tardes)",
  "competencias": [
    {
      "_id": "2",
      "nombre": "Desarrollo de APIs",
      "nivel": "Básico"
    },
    {
      "_id": "1",
      "nombre": "Diseño de Pruebas",
      "nivel": "Intermedio"
    },
    {
      "_id": "3",
      "nombre": "Programación Web",
      "nivel": "Avanzado"
    }
  ],
  "descripcion": "Estudiante enfocado en desarrollo web y calidad de software",
  "intereses": [
    "Desarrollo Web"
  ]
}
```