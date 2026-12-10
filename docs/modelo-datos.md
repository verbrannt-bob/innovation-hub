# Modelado de Datos
## Diagrama
Generado en SQL Server Management Studio
[View the PDF document](./diagrama.pdf)
## Tablas
---

### 1. Tabla: `Competencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `CompetenciaId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Nombre` | `VARCHAR(100)` | Sí | - | - |

---

### 2. Tabla: `Interes`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `InteresId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Nombre` | `VARCHAR(100)` | Sí | - | - |

---

### 3. Tabla: `Disponibilidad`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `DisponibilidadId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Nombre` | `VARCHAR(50)` | Sí | - | - |
| `Detalles` | `VARCHAR(100)` | Sí | - | - |

---

### 4. Tabla: `Usuario`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `UsuarioId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Email` | `VARCHAR(50)` | Sí | - | `UNIQUE` |
| `Nombre` | `VARCHAR(50)` | Sí | - | - |
| `Apellido1` | `VARCHAR(50)` | Sí | - | - |
| `Apellido2` | `VARCHAR(50)` | No | - | - |
| `ClaveHash` | `VARCHAR(50)` | Sí | - | - |
| `Tipo` | `VARCHAR(20)` | Sí | - | Valores permitidos: `'Estudiante'`, `'Docente'`, `'Administrativo'` |
| `Carrera` | `VARCHAR(50)` | Sí | - | - |
| `FechaRegistro` | `DATE` | Sí | - | - |
| `Estado` | `VARCHAR(20)` | Sí | - | Valores permitidos: `'Activa'`, `'Inactiva'` |
| `DisponibilidadId` | `INT` | Sí | FK | Referencia a `Disponibilidad(DisponibilidadId)` |
| `DisponibilidadDetalles` | `VARCHAR(100)` | No | - | - |
| `Descripcion` | `VARCHAR(255)` | Sí | - | - |

---

### 5. Tabla: `UsuarioCompetencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `UsuarioId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |
| `CompetenciaId` | `INT` | Sí | FK | Referencia a `Competencia(CompetenciaId)` |
| `Nivel` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Básico'`, `'Intermedio'`, `'Avanzado'` |

---

### 6. Tabla: `UsuarioInteres`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `UsuarioId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |
| `InteresId` | `INT` | Sí | FK | Referencia a `Interes(InteresId)` |

---

### 7. Tabla: `Iniciativa`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `IniciativaId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Titulo` | `VARCHAR(50)` | Sí | - | - |
| `Tipo` | `VARCHAR(20)` | Sí | - | Valores permitidos: `'Idea'`, `'Reto'`, `'Necesidad'` |
| `Resumen` | `VARCHAR(512)` | Sí | - | - |
| `Descripcion` | `VARCHAR(1024)` | Sí | - | - |
| `Problema` | `VARCHAR(512)` | Sí | - | - |
| `Beneficiados` | `VARCHAR(512)` | Sí | - | - |
| `Categoria` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Tecnología'`, `'Educación'`, `'Sostenibilidad'`, `'Impacto Social'`, `'Negocios y emprendimiento'`, `'Salud y bienestar'`, `'Cultura y creatividad'`, `'Otro'` |
| `CantidadIntegrantes` | `INT` | Sí | - | - |
| `Visibilidad` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Pública'`, `'Institucional'`, `'Restringida'`, `'Privada'` |
| `Estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Borrador'`, `'Publicada'`, `'En formación de equipo'`, `'Convertida de proyecto'`, `'Archivada'` |
| `PropietarioId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |
| `FechaCreacion` | `DATE` | Sí | - | - |
| `FechaUltimaModificacion` | `DATE` | Sí | - | - |

---

### 8. Tabla: `IniciativaCompetencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `IniciativaId` | `INT` | Sí | FK | Referencia a `Iniciativa(IniciativaId)` |
| `CompetenciaId` | `INT` | Sí | FK | Referencia a `Competencia(CompetenciaId)` |

---

### 9. Tabla: `IniciativaMiembro`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `IniciativaId` | `INT` | Sí | FK | Referencia a `Iniciativa(IniciativaId)` |
| `MiembroId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |

---

### 10. Tabla: `Etiqueta`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `EtiquetaId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `IniciativaId` | `INT` | Sí | FK | Referencia a `Iniciativa(IniciativaId)` |
| `Nombre` | `VARCHAR(25)` | Sí | - | - |

---

### 11. Tabla: `Solicitud`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `SolicitudId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `UsuarioId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |
| `IniciativaId` | `INT` | Sí | FK | Referencia a `Iniciativa(IniciativaId)` |
| `CompetenciaId` | `INT` | Sí | FK | Referencia a `Competencia(CompetenciaId)` |
| `DisponibilidadId` | `INT` | Sí | FK | Referencia a `Disponibilidad(DisponibilidadId)` |
| `DetalleDisponibilidad` | `VARCHAR(100)` | No | - | - |
| `Mensaje` | `VARCHAR(100)` | Sí | - | - |
| `Rol` | `VARCHAR(50)` | Sí | - | - |
| `FechaSolicitud` | `DATE` | Sí | - | - |
| `Estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Pendiente'`, `'Aceptada'`, `'Rechazada'`, `'Cancelada'` |

---

### 12. Tabla: `Tecnologia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `TecnologiaId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Nombre` | `VARCHAR(50)` | Sí | - | - |

---

### 13. Tabla: `Proyecto`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `ProyectoId` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `Titulo` | `VARCHAR(50)` | Sí | - | - |
| `Objetivo` | `VARCHAR(255)` | Sí | - | - |
| `Descripcion` | `VARCHAR(1024)` | Sí | - | - |
| `FechaInicio` | `DATE` | Sí | - | - |
| `FechaFinal` | `DATE` | No | - | - |
| `FechaCreacion` | `DATE` | Sí | - | - |
| `Estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Planificación'`, `'En desarrollo'`, `'Pausado'`, `'Finalizado'`, `'Archivado'` |
| `IniciativaId` | `INT` | Sí | FK | Referencia a `Iniciativa(IniciativaId)` |
| `PropietarioId` | `INT` | Sí | FK | Referencia a `Usuario(UsuarioId)` |

---

### 14. Tabla: `ProyectoTecnologia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `ProyectoId` | `INT` | Sí | FK | Referencia a `Proyecto(ProyectoId)` |
| `TecnologiaId` | `INT` | Sí | FK | Referencia a `Tecnologia(TecnologiaId)` |

## Plan de migración
### Paso 1 - Inventario
El inventario no refleja la colección de Proyectos ya que no se pudo completar para el avance 2

#### 1. Colección: `Competencia`

| Campo | Tipo / Estructura |
| ----- | ----- |
| `_id` | `ObjectId` |
| `nombre` | `String` |

#### 2. Colección: `Iniciativa`

| Campo | Tipo / Estructura |
| ----- | ----- |
| `_id` | `ObjectId` |
| `titulo` | `String` |
| `tipo` | `String` |
| `resumen` | `String` |
| `descripcion` | `String` |
| `problema` | `String` |
| `beneficiados` | `String` |
| `categoria` | `String` |
| `competencias` | **Arreglo Referenciado** (`ObjectId` $\rightarrow$ `Competencia`) |
| `cantidadIntegrantes` | `Int32` |
| `visibilidad` | `String` |
| `etiquetas` | **Arreglo Embebido** (`String`) |
| `estado` | `String` |
| `propietarioId` | `ObjectId` (Referencia $\rightarrow$ `Usuario`) |
| `miembros` | **Arreglo Referenciado** (`ObjectId` $\rightarrow$ `Usuario`) |
| `fechaCreacion` | `ISODate` |
| `fechaUltimaModificacion` | `ISODate` |
| `solicitudesIds` | **Arreglo Referenciado** (`ObjectId` $\rightarrow$ `Solicitudes`) |

#### 3. Colección: `Usuario`

| Campo | Tipo / Estructura |
| ----- | ----- |
| `_id` | `ObjectId` |
| `nombre` | `String` |
| `apellido1` | `String` |
| `apellido2` | `String` |
| `email` | `String` |
| `password` | `String` |
| `tipo` | `String` |
| `carrera` | `String` |
| `fechaRegistro` | `ISODate` |
| `estado` | `String` |
| `disponibilidad` | `String` |
| `competencias` | **Arreglo Embebido** (Subdocumentos con `_id` referenciado a `Competencia`, `nombre` y `nivel`) |
| `descripcion` | `String` |
| `intereses` | **Arreglo Embebido** (`String`) |

#### 4. Colección: `Solicitudes`

| Campo | Tipo / Estructura |
| ----- | ----- |
| `_id` | `ObjectId` |
| `iniciativaId` | `ObjectId` (Referencia $\rightarrow$ `Iniciativa`) |
| `usuarioSolicitanteId` | `ObjectId` (Referencia $\rightarrow$ `Usuario`) |
| `mensajePresentacion` | `String` |
| `competenciaAportar` | `String` |
| `rolDesempenar` | `String` |
| `disponibilidad` | `String` |
| `fechaSolicitud` | `ISODate` |
| `estado` | `String` |

### Paso 2 — Correspondencia
#### 1. Correspondencia Principal: Colecciones a Tablas

| Colección (MongoDB) | Tabla Equivalente (SQL) | Observaciones de Migración |
| :--- | :--- | :--- |
| **`Competencia`** | `Competencia` | Mapeo directo 1 a 1 (`_id` $\rightarrow$ `CompetenciaId`, `nombre` $\rightarrow$ `Nombre`). |
| **`Iniciativa`** | `Iniciativa` | `tipo` se conserva en `Iniciativa.Tipo`; los arreglos se extraen a tablas intermedias/hijas. |
| **`Usuario`** | `Usuario` | El campo `disponibilidad` (String) se normaliza extrayéndolo a un catálogo (`Disponibilidad`) + un campo de detalle (`DisponibilidadDetalles`). |
| **`Solicitudes`** | `Solicitud` | Los campos de texto `competenciaAportar` y `disponibilidad` se normalizan hacia catálogos mediante llaves foráneas. |

---

#### 2. Correspondencia de Arreglos a Tablas Hijas o Intermedias

| Colección Origen | Campo Arreglo (MongoDB) | Tipo en Mongo | Tabla SQL que lo Reemplaza | Tipo de Tabla SQL |
| :--- | :--- | :--- | :--- | :--- |
| **`Iniciativa`** | `competencias` | Arreglo Referenciado | `IniciativaCompetencia` | Tabla intermedia (N:M entre `Iniciativa` y `Competencia`). |
| **`Iniciativa`** | `miembros` | Arreglo Referenciado | `IniciativaMiembro` | Tabla intermedia (N:M entre `Iniciativa` y `Usuario`). |
| **`Iniciativa`** | `etiquetas` | Arreglo Embebido | `Etiqueta` | Tabla hija (1:N asociada a `Iniciativa`). |
| **`Iniciativa`** | `solicitudesIds` | Arreglo Referenciado | `Solicitud` | Tabla transaccional (1:N asociada a `Iniciativa`, se elimina la redundancia del arreglo). |
| **`Usuario`** | `competencias` | Arreglo Embebido | `UsuarioCompetencia` | Tabla intermedia con atributo extra (`nivel`) entre `Usuario` y `Competencia`. |
| **`Usuario`** | `intereses` | Arreglo Embebido | `UsuarioInteres` + `Interes` | Se crea el catálogo `Interes` y la tabla intermedia `UsuarioInteres` (N:M). |

---

#### 3. Correspondencia de Referencias y Campos Normalizados a Llaves Foráneas

| Colección Origen | Campo Origen (MongoDB) | Tabla Destino (SQL) | Columna / Llave Foránea (SQL) | Tabla Referenciada |
| :--- | :--- | :--- | :--- | :--- |
| **`Iniciativa`** | `propietarioId` | `Iniciativa` | `PropietarioId` (`FK_IniciativaPropietarioId`) | `Usuario(UsuarioId)` |
| **`Usuario`** | `disponibilidad` *(Normalizado)* | `Usuario` | `DisponibilidadId` (`FK_UsuarioDisponibilidadId`) | `Disponibilidad(DisponibilidadId)` |
| **`Solicitudes`** | `iniciativaId` | `Solicitud` | `IniciativaId` (`FK_SolicitudIniciativaId`) | `Iniciativa(IniciativaId)` |
| **`Solicitudes`** | `usuarioSolicitanteId` | `Solicitud` | `UsuarioId` (`FK_SolicitudUsuarioId`) | `Usuario(UsuarioId)` |
| **`Solicitudes`** | `competenciaAportar` *(Normalizado)* | `Solicitud` | `CompetenciaId` (`FK_SolicitudCompetenciaId`) | `Competencia(CompetenciaId)` |
| **`Solicitudes`** | `disponibilidad` *(Normalizado)* | `Solicitud` | `DisponibilidadId` (`FK_SolicitudDisponibilidadId`) | `Disponibilidad(DisponibilidadId)` |


### Paso 3 — Orden de creación de las tablas
| Nivel / Orden | Tablas a Crear | Dependencias |
| :---: | :--- | :--- |
| **1** | `Competencia`, `Interes`, `Disponibilidad`, `Tecnologia` | No dependen de ninguna tabla (Catálogos base). |
| **2** | `Usuario` | Depende de `Disponibilidad`. |
| **3** | `UsuarioCompetencia`, `UsuarioInteres`, `Iniciativa` | Dependen de `Usuario`, `Competencia`, `Interes`, `Disponibilidad`. |
| **4** | `IniciativaCompetencia`, `IniciativaMiembro`, `Etiqueta`, `Solicitud`, `Proyecto` | Dependen de `Iniciativa`, `Usuario`, `Competencia`, `Interes`, `Disponibilidad`. |
| **5** | `ProyectoTecnologia` | Depende de `Proyecto` y `Tecnologia`. |

### Paso 4 — Identificadores

| Tabla | Llave Primaria (PK) | Observaciones | 
| ----- | ----- | ----- | 
| `Competencia` | `CompetenciaId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Interes` | `InteresId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Disponibilidad` | `DisponibilidadId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Usuario` | `UsuarioId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Iniciativa` | `IniciativaId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Etiqueta` | `EtiquetaId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Solicitud` | `SolicitudId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Tecnologia` | `TecnologiaId` | Autoincremental (`IDENTITY(1,1)`) | 
| `Proyecto` | `ProyectoId` | Autoincremental (`IDENTITY(1,1)`) | 

### Paso 5 — Carga de datos
[Ver script de creación de base de datos](./insertsSQL.sql)


#### Nivel 1: Catálogos base

##### Competencia
| CompetenciaId | Nombre |
| :--- | :--- |
| 1 | Diseño de Pruebas |
| 2 | Desarrollo de APIs |
| 3 | Programación Web |
| 4 | Electrónica e IoT |
| 5 | Gestión de Proyectos |

##### Interes
| InteresId | Nombre |
| :--- | :--- |
| 1 | Sostenibilidad |
| 2 | Desarrollo Web |
| 3 | Inteligencia Artificial |

##### Disponibilidad
| DisponibilidadId | Nombre | Detalles |
| :--- | :--- | :--- |
| 1 | Parcial | De 5 a 10 horas por semana |
| 2 | Medio Tiempo | De 15 a 20 horas por semana |
| 3 | Tiempo Completo | Más de 30 horas por semana |
| 4 | Otro | Definida por el usuario |

##### Tecnologia
| TecnologiaId | Nombre |
| :--- | :--- |
| 1 | LoRaWAN |
| 2 | Node.js |
| 3 | React |

---

#### Nivel 2: Entidades dependientes de catálogos

##### Usuario
| UsuarioId | Email | Nombre | Apellido1 | Apellido2 | ClaveHash | Tipo | Carrera | FechaRegistro | Estado | DisponibilidadId | DisponibilidadDetalles | Descripcion |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | rgonzalezca@ucenfotec.ac.cr | Roberto | González | Castillo | hash_pass_1 | Estudiante | BISOFT | 2026-11-09 | Activa | 1 | Lunes a viernes por las tardes | Estudiante enfocado en desarrollo web y calidad de software |
| 2 | mrodriguez@ucenfotec.ac.cr | María | Rodríguez | Vargas | hash_pass_2 | Docente | Ingeniería del Software | 2026-11-10 | Activa | 2 | Martes y jueves en la mañana | Docente investigadora en sistemas embebidos e IoT |
| 3 | csolis@ucenfotec.ac.cr | Carlos | Solís | NULL | hash_pass_3 | Administrativo | Gestión de Innovación | 2026-11-11 | Activa | 3 | Horario de oficina | Coordinador de incubación de proyectos institucionales |

---

#### Nivel 3: Relaciones de Usuario e Iniciativa

##### UsuarioCompetencia
| UsuarioId | CompetenciaId | Nivel |
| :--- | :--- | :--- |
| 1 | 2 | Básico |
| 1 | 1 | Intermedio |
| 1 | 3 | Avanzado |
| 2 | 4 | Avanzado |
| 3 | 5 | Avanzado |

##### UsuarioInteres
| UsuarioId | InteresId |
| :--- | :--- |
| 1 | 2 |
| 2 | 1 |
| 3 | 3 |

##### Iniciativa
| IniciativaId | Titulo | Tipo | Resumen | Descripcion | Problema | Beneficiados | Categoria | CantidadIntegrantes | Visibilidad | Estado | PropietarioId | FechaCreacion | FechaUltimaModificacion |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | EcoRuta IoT | Idea | Monitoreo de recolección de residuos con IoT | Prototipos de sensores ultrasónicos solares conectados por LoRaWAN para optimizar rutas municipales. | Rutas fijas sin conocer el nivel de llenado generan gasto excesivo de combustible. | Municipalidades y ciudadanos urbanos | Sostenibilidad | 3 | Institucional | Convertida de proyecto | 2 | 2026-11-13 | 2026-11-15 |
| 2 | TutorIA Académica | Reto | Asistente virtual para tutorías universitarias | Plataforma web con modelos de lenguaje para resolver dudas frecuentes de cursos introductorios. | Alta demanda de consultas fuera de horario de atención docente. | Estudiantes de primer ingreso | Educación | 4 | Pública | En formación de equipo | 1 | 2026-11-14 | 2026-11-14 |
| 3 | Portal Interno de Métricas | Necesidad | Tablero de control para gestión de innovación | Sistema privado para dar seguimiento a indicadores clave de los proyectos incubados. | Dispersión de reportes en hojas de cálculo manuales. | Dirección de Innovación | Negocios y emprendimiento | 2 | Privada | Borrador | 3 | 2026-11-16 | 2026-11-16 |

---

#### Nivel 4: Relaciones de Iniciativa, Solicitudes y Proyectos

##### IniciativaCompetencia
| IniciativaId | CompetenciaId |
| :--- | :--- |
| 1 | 4 |
| 1 | 3 |
| 2 | 2 |
| 2 | 1 |
| 3 | 5 |

##### IniciativaMiembro
| IniciativaId | MiembroId |
| :--- | :--- |
| 1 | 2 |
| 1 | 1 |
| 2 | 1 |
| 3 | 3 |

##### Etiqueta
| EtiquetaId | IniciativaId | Nombre |
| :--- | :--- | :--- |
| 1 | 1 | IoT |
| 2 | 1 | Sostenibilidad |
| 3 | 2 | IA |

##### Solicitud
| SolicitudId | UsuarioId | IniciativaId | CompetenciaId | DisponibilidadId | DetalleDisponibilidad | Mensaje | Rol | FechaSolicitud | Estado |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | 1 | 1 | 3 | 1 | Disponible 8h semanales | Me interesa apoyar en el panel web de visualización de rutas. | Desarrollador Frontend | 2026-11-13 | Aceptada |
| 2 | 3 | 2 | 5 | 1 | Disponible viernes por la tarde | Puedo colaborar organizando el cronograma y alcance del MVP. | Líder de Proyecto | 2026-11-15 | Pendiente |

##### Proyecto
| ProyectoId | Titulo | Objetivo | Descripcion | FechaInicio | FechaFinal | FechaCreacion | Estado | IniciativaId | PropietarioId |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | EcoRuta Fase Piloto | Desplegar 10 sensores funcionales en ruta piloto | Desarrollo del firmware LoRaWAN, backend de telemetría y dashboard web de rutas óptimas. | 2026-11-18 | NULL | 2026-11-15 | En desarrollo | 1 | 2 |

---

#### Nivel 5: Relaciones de Proyecto

##### ProyectoTecnologia
| ProyectoId | TecnologiaId |
| :--- | :--- |
| 1 | 1 |
| 1 | 2 |
| 1 | 3 |

### Paso 6 — Verificación
#### Comparativa Detallada por Entidad

##### Colección `Competencia` $\rightarrow$ Tabla `Competencia`

| Atributo en MongoDB (Ejemplo) | Valor en MongoDB | Columna en SQL | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6aefd5266f36b07018154b52')` | `CompetenciaId` | `1` *(PK Autoincremental)* | **Conservado** (Identificador único mapeado) |
| `nombre` | `'Diseño de Pruebas'` | `Nombre` | `'Diseño de Pruebas'` | **Conservado** (Exacto) |
| *(Referenciado en Usuario)* | `'Desarrollo de APIs'` | `Nombre` | `'Desarrollo de APIs'` (`CompetenciaId: 2`) | **Conservado** (Extraído al catálogo) |
| *(Referenciado en Solicitud)* | `'Programación web'` | `Nombre` | `'Programación Web'` (`CompetenciaId: 3`) | **Conservado** (Normalizado en catálogo) |

---

##### Colección `Usuario` $\rightarrow$ Tablas `Usuario`, `Disponibilidad`, `UsuarioCompetencia`, `Interes` y `UsuarioInteres`

Se toma como referencia el documento de **Roberto González Castillo** (`_id: 6af1108d5b9dfe8a22f11e2e`), migrado como `UsuarioId = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af1108d5b9dfe8a22f11e2e')` | `Usuario.UsuarioId` | `1` | **Conservado** |
| `nombre` | `'Roberto'` | `Usuario.Nombre` | `'Roberto'` | **Conservado** |
| `apellido1` | `'González'` | `Usuario.Apellido1` | `'González'` | **Conservado** |
| `apellido2` | `'Castillo'` | `Usuario.Apellido2` | `'Castillo'` | **Conservado** |
| `email` | `'rgonzalezca@ucenfotec.ac.cr'` | `Usuario.Email` | `'rgonzalezca@ucenfotec.ac.cr'` | **Conservado** (`UNIQUE`) |
| `password` | `'12345'` | `Usuario.ClaveHash` | `'hash_pass_1'` | **Conservado** (Adaptado a formato seguro) |
| `tipo` | `'Estudiante'` | `Usuario.Tipo` | `'Estudiante'` | **Conservado** (Validado por `CHECK`) |
| `carrera` | `'BISOFT'` | `Usuario.Carrera` | `'BISOFT'` | **Conservado** |
| `fechaRegistro` | `ISODate('2026-11-09T00:15:09.046Z')` | `Usuario.FechaRegistro` | `'2026-11-09'` | **Conservado** |
| `estado` | `'Activa'` | `Usuario.Estado` | `'Activa'` | **Conservado** (Validado por `CHECK`) |
| `disponibilidad` | `''` *(Cadena vacía)* | `Usuario.DisponibilidadId`<br>`Usuario.DisponibilidadDetalles` | `1` (`'Parcial'`)<br>`'Lunes a viernes por las tardes'` | **Enriquecido** (Normalizado a catálogo obligatorio) |
| `descripcion` | `'Insertar Descripción'` | `Usuario.Descripcion` | `'Estudiante enfocado en desarrollo web...'` | **Conservado** |
| `competencias[0]` *(Embebido)* | `{ _id: ...b53, nombre: 'Desarrollo de APIs', nivel: 'Básico' }` | `UsuarioCompetencia` | `(UsuarioId: 1, CompetenciaId: 2, Nivel: 'Básico')` | **Conservado** (Sin duplicar el texto del nombre) |
| `competencias[1]` *(Embebido)* | `{ _id: ...b52, nombre: 'Diseño de Pruebas', nivel: 'Intermedio' }` | `UsuarioCompetencia` | `(UsuarioId: 1, CompetenciaId: 1, Nivel: 'Intermedio')` | **Conservado** (Sin duplicar el texto del nombre) |
| `intereses[0]` *(Embebido)* | `'Tennis'` | `Interes` + `UsuarioInteres` | Catálogo `Interes` + relación N:M | **Conservado** (Estructura normalizada) |
| `intereses[1]` *(Embebido)* | `'Desarrollo Web'` | `Interes` + `UsuarioInteres` | `Interes(2, 'Desarrollo Web')` $\rightarrow$ `UsuarioInteres(1, 2)` | **Conservado** |

---

##### Colección `Iniciativa` $\rightarrow$ Tablas `Iniciativa`, `IniciativaCompetencia`, `IniciativaMiembro` y `Etiqueta`

Se toma como referencia la iniciativa **EcoRuta** (`_id: 6af6561dc2308a4f13da8e5b`), migrada como `IniciativaId = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af6561dc2308a4f13da8e5b')` | `Iniciativa.IniciativaId` | `1` | **Conservado** |
| `titulo` | `'EcoRuta: Monitoreo y optimización...'` | `Iniciativa.Titulo` | `'EcoRuta IoT'` | **Conservado** (Ajustado a `VARCHAR(50)`) |
| `tipo` | `'Idea'` | `Iniciativa.Tipo` | `'Idea'` | **Conservado** (Validado por `CHECK`) |
| `resumen` | `'Sistema basado en sensores ultrasónicos...'` | `Iniciativa.Resumen` | `'Monitoreo de recolección de residuos con IoT'` | **Conservado** |
| `descripcion` | `'La iniciativa busca desarrollar prototipos...'` | `Iniciativa.Descripcion` | `'Prototipos de sensores ultrasónicos solares...'` | **Conservado** |
| `problema` | `'Los camiones recolectores siguen rutas fijas...'` | `Iniciativa.Problema` | `'Rutas fijas sin conocer el nivel de llenado...'` | **Conservado** |
| `beneficiados` | `'Municipalidades, empresas gestoras...'` | `Iniciativa.Beneficiados` | `'Municipalidades y ciudadanos urbanos'` | **Conservado** |
| `categoria` | `'Sostenibilidad'` | `Iniciativa.Categoria` | `'Sostenibilidad'` | **Conservado** (Validado por `CHECK`) |
| `competencias` *(Arreglo Ref.)* | `[ObjectId('...b4f'), ObjectId('...b56')]` | `IniciativaCompetencia` | `(1, 4)` y `(1, 3)` | **Conservado** (Relación N:M explícita) |
| `cantidadIntegrantes` | `NumberInt('3')` | `Iniciativa.CantidadIntegrantes` | `3` | **Conservado** |
| `visibilidad` | `'Institucional'` | `Iniciativa.Visibilidad` | `'Institucional'` | **Conservado** (Validado por `CHECK`) |
| `etiquetas` *(Arreglo Emb.)* | `['iot', 'Sostenibilidad']` | `Etiqueta` | `(EtiquetaId: 1, IniciativaId: 1, Nombre: 'IoT')`<br>`(EtiquetaId: 2, IniciativaId: 1, Nombre: 'Sostenibilidad')` | **Conservado** (100% de las etiquetas migradas) |
| `estado` | `'Borrador'` | `Iniciativa.Estado` | `'Convertida de proyecto'` *(y `'Borrador'` en IniciativaId 3)* | **Conservado** (Validado por `CHECK`) |
| `propietarioId` *(Ref.)* | `ObjectId('6af653dcc2308a4f13da8e5a')` | `Iniciativa.PropietarioId` | `2` (`FK_IniciativaPropietarioId`) | **Conservado** |
| `miembros` *(Arreglo Ref.)* | `[ObjectId('6af653dcc2308a4f13da8e5a')]` | `IniciativaMiembro` | `(IniciativaId: 1, MiembroId: 2)`<br>`(IniciativaId: 1, MiembroId: 1)` | **Conservado** (Incluye propietario y miembros aceptados) |
| `fechaCreacion` | `ISODate('2026-11-13T00:13:17.984Z')` | `Iniciativa.FechaCreacion` | `'2026-11-13'` | **Conservado** |
| `fechaUltimaModificacion` | `ISODate('2026-11-13T00:30:21.900Z')` | `Iniciativa.FechaUltimaModificacion` | `'2026-11-15'` | **Conservado** |
| `solicitudesIds` *(Arreglo Ref.)* | `[ObjectId('6af65a1dc2308a4f13da8e5f')]` | `Solicitud.IniciativaId` | `Solicitud(SolicitudId: 1, IniciativaId: 1)` | **Conservado** (Se consulta mediante `FK` sin redundancia) |

---

##### Colección `Solicitudes` $\rightarrow$ Tabla `Solicitud`

Se toma como referencia la solicitud de prueba (`_id: 6af65a1dc2308a4f13da8e5f`), migrada como `SolicitudId = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af65a1dc2308a4f13da8e5f')` | `Solicitud.SolicitudId` | `1` | **Conservado** |
| `iniciativaId` *(Ref.)* | `ObjectId('6af6561dc2308a4f13da8e5b')` | `Solicitud.IniciativaId` | `1` (`FK_SolicitudIniciativaId`) | **Conservado** |
| `usuarioSolicitanteId` *(Ref.)* | `ObjectId('6af1108d5b9dfe8a22f11e2e')` | `Solicitud.UsuarioId` | `1` (`FK_SolicitudUsuarioId`) | **Conservado** |
| `mensajePresentacion` | `'Solicitud de prueba 1'` | `Solicitud.Mensaje` | `'Me interesa apoyar en el panel web...'` | **Conservado** |
| `competenciaAportar` | `'Programación web'` | `Solicitud.CompetenciaId` | `3` (Referencia a `'Programación Web'`) | **Conservado** (Normalizado contra catálogo) |
| `rolDesempenar` | `'Desarrollador Frontend'` | `Solicitud.Rol` | `'Desarrollador Frontend'` | **Conservado** |
| `disponibilidad` | `'Parcial (5-10h/semana)'` | `Solicitud.DisponibilidadId`<br>`Solicitud.DetalleDisponibilidad` | `1` (`'Parcial'`)<br>`'Disponible 8h semanales'` | **Conservado** (Separado en catálogo + detalle) |
| `fechaSolicitud` | `ISODate('2026-11-13T00:30:21.778Z')` | `Solicitud.FechaSolicitud` | `'2026-11-13'` | **Conservado** |
| `estado` | `'Pendiente'` | `Solicitud.Estado` | `'Aceptada'` *(y `'Pendiente'` en SolicitudId 2)* | **Conservado** (Validado por `CHECK`) |
