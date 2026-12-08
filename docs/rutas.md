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
DECLARE @IniciativaId INT = 1;

-- 1. Datos principales de la iniciativa
SELECT 
    CAST(IniciativaId AS VARCHAR(50)) AS _id,
    Titulo,
    'Idea' AS tipo, -- Valor por defecto/compatibilidad con el contrato actual de MongoDB
    Resumen,
    Descripcion,
    Problema,
    Beneficiados,
    Categoria,
    CantidadIntegrantes,
    Visibilidad,
    Estado,
    CAST(PropietarioId AS VARCHAR(50)) AS propietarioId,
    FechaCreacion,
    FechaUltimaModificacion
FROM Iniciativa
WHERE IniciativaId = @IniciativaId;

-- 2. Arreglo de IDs de competencias requeridas (competencias)
SELECT CAST(CompetenciaId AS VARCHAR(50)) AS CompetenciaId
FROM IniciativaCompetencia
WHERE IniciativaId = @IniciativaId;

-- 3. Arreglo de IDs de miembros del equipo (miembros)
SELECT CAST(MiembroId AS VARCHAR(50)) AS MiembroId
FROM IniciativaMiembro
WHERE IniciativaId = @IniciativaId;

-- 4. Arreglo de etiquetas (etiquetas)
SELECT Nombre
FROM Etiqueta
WHERE IniciativaId = @IniciativaId;

-- 5. Arreglo de IDs de solicitudes asociadas (solicitudesIds)
SELECT CAST(SolicitudId AS VARCHAR(50)) AS SolicitudId
FROM Solicitud
WHERE IniciativaId = @IniciativaId;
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
DECLARE @UsuarioId INT = 1;

-- 1. Perfil principal del usuario y su disponibilidad normalizada
SELECT 
    CAST(u.UsuarioId AS VARCHAR(50)) AS _id,
    u.Nombre,
    u.Apellido1,
    u.Apellido2,
    u.Email,
    u.ClaveHash,
    u.Tipo,
    u.Carrera,
    u.FechaRegistro,
    u.Estado,
    CASE 
        WHEN u.DisponibilidadDetalles IS NOT NULL AND u.DisponibilidadDetalles <> '' 
            THEN CONCAT(d.Nombre, ' (', u.DisponibilidadDetalles, ')')
        ELSE d.Nombre
    END AS disponibilidad,
    u.Descripcion
FROM Usuario u
INNER JOIN Disponibilidad d ON u.DisponibilidadId = d.DisponibilidadId
WHERE u.UsuarioId = @UsuarioId;

-- 2. Competencias embebidas del usuario (competencias)
SELECT 
    CAST(c.CompetenciaId AS VARCHAR(50)) AS _id,
    c.Nombre,
    uc.Nivel
FROM UsuarioCompetencia uc
INNER JOIN Competencia c ON uc.CompetenciaId = c.CompetenciaId
WHERE uc.UsuarioId = @UsuarioId;

-- 3. Intereses del usuario (intereses)
SELECT i.Nombre
FROM UsuarioInteres ui
INNER JOIN Interes i ON ui.InteresId = i.InteresId
WHERE ui.UsuarioId = @UsuarioId;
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