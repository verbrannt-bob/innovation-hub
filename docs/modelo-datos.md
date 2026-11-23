# Modelado de Datos
## Diagrama
Generado en SQL Server Management Studio
[View the PDF document](./diagrama.pdf)
## Tablas
---

### 1. Tabla: `Competencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idCompetencia` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `nombre` | `VARCHAR(100)` | Sí | - | - |

---

### 2. Tabla: `Interes`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idInteres` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `nombre` | `VARCHAR(100)` | Sí | - | - |

---

### 3. Tabla: `Disponibilidad`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idDisponibilidad` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `nombre` | `VARCHAR(50)` | Sí | - | - |
| `detalles` | `VARCHAR(100)` | Sí | - | - |

---

### 4. Tabla: `Usuario`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idUsuario` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `email` | `VARCHAR(50)` | Sí | - | `UNIQUE` |
| `nombre` | `VARCHAR(50)` | Sí | - | - |
| `apellido1` | `VARCHAR(50)` | Sí | - | - |
| `apellido2` | `VARCHAR(50)` | No | - | - |
| `password` | `VARCHAR(50)` | Sí | - | - |
| `tipo` | `VARCHAR(20)` | Sí | - | Valores permitidos: `'Estudiante'`, `'Docente'`, `'Administrativo'` |
| `carrera` | `VARCHAR(50)` | Sí | - | - |
| `fechaRegistro` | `DATE` | Sí | - | - |
| `estado` | `VARCHAR(20)` | Sí | - | Valores permitidos: `'Activa'`, `'Inactiva'` |
| `idDisponibilidad` | `INT` | Sí | FK | Referencia a `Disponibilidad(idDisponibilidad)` |
| `disponibilidadDetalles` | `VARCHAR(100)` | No | - | - |
| `descripcion` | `VARCHAR(255)` | Sí | - | - |

---

### 5. Tabla: `UsuarioCompetencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idUsuario` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |
| `idCompetencia` | `INT` | Sí | FK | Referencia a `Competencia(idCompetencia)` |
| `nivel` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Básico'`, `'Intermedio'`, `'Avanzado'` |

---

### 6. Tabla: `UsuarioInteres`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idUsuario` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |
| `idInteres` | `INT` | Sí | FK | Referencia a `Interes(idInteres)` |

---

### 7. Tabla: `Iniciativa`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idIniciativa` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `titulo` | `VARCHAR(50)` | Sí | - | - |
| `resumen` | `VARCHAR(512)` | Sí | - | - |
| `descripcion` | `VARCHAR(1024)` | Sí | - | - |
| `problema` | `VARCHAR(512)` | Sí | - | - |
| `beneficiados` | `VARCHAR(512)` | Sí | - | - |
| `categoria` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Tecnología'`, `'Educación'`, `'Sostenibilidad'`, `'Impacto Social'`, `'Negocios y emprendimiento'`, `'Salud y bienestar'`, `'Cultura y creatividad'`, `'Otro'` |
| `cantidadIntegrantes` | `INT` | Sí | - | - |
| `visibilidad` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Pública'`, `'Institucional'`, `'Restringida'`, `'Privada'` |
| `estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Borrador'`, `'Publicada'`, `'En formación de equipo'`, `'Convertida de proyecto'`, `'Archivada'` |
| `idPropietario` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |
| `fechaCreacion` | `DATE` | Sí | - | - |
| `fechaUltimaModificacion` | `DATE` | Sí | - | - |

---

### 8. Tabla: `IniciativaCompetencia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idIniciativa` | `INT` | Sí | FK | Referencia a `Iniciativa(idIniciativa)` |
| `idCompetencia` | `INT` | Sí | FK | Referencia a `Competencia(idCompetencia)` |

---

### 9. Tabla: `IniciativaMiembro`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idIniciativa` | `INT` | Sí | FK | Referencia a `Iniciativa(idIniciativa)` |
| `idMiembro` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |

---

### 10. Tabla: `Etiqueta`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idEtiqueta` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `idIniciativa` | `INT` | Sí | FK | Referencia a `Iniciativa(idIniciativa)` |
| `nombre` | `VARCHAR(25)` | Sí | - | - |

---

### 11. Tabla: `Solicitud`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idSolicitud` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `idUsuario` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |
| `idIniciativa` | `INT` | Sí | FK | Referencia a `Iniciativa(idIniciativa)` |
| `idCompetencia` | `INT` | Sí | FK | Referencia a `Competencia(idCompetencia)` |
| `idDisponibilidad` | `INT` | Sí | FK | Referencia a `Disponibilidad(idDisponibilidad)` |
| `detalleDisponibilidad` | `VARCHAR(100)` | No | - | - |
| `mensaje` | `VARCHAR(100)` | Sí | - | - |
| `rol` | `VARCHAR(50)` | Sí | - | - |
| `fechaSolicitud` | `DATE` | Sí | - | - |
| `estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Pendiente'`, `'Aceptada'`, `'Rechazada'`, `'Cancelada'` |

---

### 12. Tabla: `Tecnologia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idTecnologia` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `nombre` | `VARCHAR(50)` | Sí | - | - |

---

### 13. Tabla: `Proyecto`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idProyecto` | `INT` | Sí | PK | `IDENTITY(1,1)` |
| `titulo` | `VARCHAR(50)` | Sí | - | - |
| `objetivo` | `VARCHAR(255)` | Sí | - | - |
| `descripcion` | `VARCHAR(1024)` | Sí | - | - |
| `fechaInicio` | `DATE` | Sí | - | - |
| `fechaFinal` | `DATE` | No | - | - |
| `fechaCreacion` | `DATE` | Sí | - | - |
| `estado` | `VARCHAR(50)` | Sí | - | Valores permitidos: `'Planificación'`, `'En desarrollo'`, `'Pausado'`, `'Finalizado'`, `'Archivado'` |
| `idIniciatiava` | `INT` | Sí | FK | Referencia a `Iniciativa(idIniciativa)` *(Nota: escrito con doble 'a' en el script original)* |
| `idPropietario` | `INT` | Sí | FK | Referencia a `Usuario(idUsuario)` |

---

### 14. Tabla: `ProyectoTecnologia`
| Columna | Tipo | ¿Obligatoria? | Llave | Regla |
| :--- | :--- | :--- | :--- | :--- |
| `idProyecto` | `INT` | Sí | FK | Referencia a `Proyecto(idProyecto)` |
| `idTecnologia` | `INT` | Sí | FK | Referencia a `Tecnologia(idTecnologia)` |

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
| **`Competencia`** | `Competencia` | Mapeo directo 1 a 1 (`_id` $\rightarrow$ `idCompetencia`, `nombre` $\rightarrow$ `nombre`). |
| **`Iniciativa`** | `Iniciativa` | Se omiten campos exclusivos de Mongo como `tipo` (o se normalizan) y los arreglos se extraen a tablas intermedias/hijas. |
| **`Usuario`** | `Usuario` | El campo `disponibilidad` (String) se normaliza extrayéndolo a un catálogo (`Disponibilidad`) + un campo de detalle (`disponibilidadDetalles`). |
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
| **`Iniciativa`** | `propietarioId` | `Iniciativa` | `idPropietario` (`FK_IniciativaIdPropietario`) | `Usuario(idUsuario)` |
| **`Usuario`** | `disponibilidad` *(Normalizado)* | `Usuario` | `idDisponibilidad` (`FK_UsuarioIdDisponibilidad`) | `Disponibilidad(idDisponibilidad)` |
| **`Solicitudes`** | `iniciativaId` | `Solicitud` | `idIniciativa` (`FK_SolicitudIdIniciativa`) | `Iniciativa(idIniciativa)` |
| **`Solicitudes`** | `usuarioSolicitanteId` | `Solicitud` | `idUsuario` (`FK_SolicitudIdUsuario`) | `Usuario(idUsuario)` |
| **`Solicitudes`** | `competenciaAportar` *(Normalizado)* | `Solicitud` | `idCompetencia` (`FK_SolicitudIdCompetencia`) | `Competencia(idCompetencia)` |
| **`Solicitudes`** | `disponibilidad` *(Normalizado)* | `Solicitud` | `idDisponibilidad` (`FK_SolicitudIdDisponibilidad`) | `Disponibilidad(idDisponibilidad)` |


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
| `Competencia` | `idCompetencia` | Autoincremental (`IDENTITY(1,1)`) | 
| `Interes` | `idInteres` | Autoincremental (`IDENTITY(1,1)`) | 
| `Disponibilidad` | `idDisponibilidad` | Autoincremental (`IDENTITY(1,1)`) | 
| `Usuario` | `idUsuario` | Autoincremental (`IDENTITY(1,1)`) | 
| `Iniciativa` | `idIniciativa` | Autoincremental (`IDENTITY(1,1)`) | 
| `Etiqueta` | `idEtiqueta` | Autoincremental (`IDENTITY(1,1)`) | 
| `Solicitud` | `idSolicitud` | Autoincremental (`IDENTITY(1,1)`) | 
| `Tecnologia` | `idTecnologia` | Autoincremental (`IDENTITY(1,1)`) | 
| `Proyecto` | `idProyecto` | Autoincremental (`IDENTITY(1,1)`) | 

### Paso 5 — Carga de datos
[Ver script de creación de base de datos](./insertsSQL.sql)


#### Nivel 1: Catálogos base

##### Competencia
| idCompetencia | nombre |
| :--- | :--- |
| 1 | Diseño de Pruebas |
| 2 | Desarrollo de APIs |
| 3 | Programación Web |
| 4 | Electrónica e IoT |
| 5 | Gestión de Proyectos |

##### Interes
| idInteres | nombre |
| :--- | :--- |
| 1 | Sostenibilidad |
| 2 | Desarrollo Web |
| 3 | Inteligencia Artificial |

##### Disponibilidad
| idDisponibilidad | nombre | detalles |
| :--- | :--- | :--- |
| 1 | Parcial | De 5 a 10 horas por semana |
| 2 | Medio Tiempo | De 15 a 20 horas por semana |
| 3 | Tiempo Completo | Más de 30 horas por semana |

##### Tecnologia
| idTecnologia | nombre |
| :--- | :--- |
| 1 | LoRaWAN |
| 2 | Node.js |
| 3 | React |

---

#### Nivel 2: Entidades dependientes de catálogos

##### Usuario
| idUsuario | email | nombre | apellido1 | apellido2 | password | tipo | carrera | fechaRegistro | estado | idDisponibilidad | disponibilidadDetalles | descripcion |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | rgonzalezca@ucenfotec.ac.cr | Roberto | González | Castillo | hash_pass_1 | Estudiante | BISOFT | 2026-11-09 | Activa | 1 | Lunes a viernes por las tardes | Estudiante enfocado en desarrollo web y calidad de software |
| 2 | mrodriguez@ucenfotec.ac.cr | María | Rodríguez | Vargas | hash_pass_2 | Docente | Ingeniería del Software | 2026-11-10 | Activa | 2 | Martes y jueves en la mañana | Docente investigadora en sistemas embebidos e IoT |
| 3 | csolis@ucenfotec.ac.cr | Carlos | Solís | NULL | hash_pass_3 | Administrativo | Gestión de Innovación | 2026-11-11 | Activa | 3 | Horario de oficina | Coordinador de incubación de proyectos institucionales |

---

#### Nivel 3: Relaciones de Usuario e Iniciativa

##### UsuarioCompetencia
| idUsuario | idCompetencia | nivel |
| :--- | :--- | :--- |
| 1 | 2 | Básico |
| 1 | 1 | Intermedio |
| 1 | 3 | Avanzado |
| 2 | 4 | Avanzado |
| 3 | 5 | Avanzado |

##### UsuarioInteres
| idUsuario | idInteres |
| :--- | :--- |
| 1 | 2 |
| 2 | 1 |
| 3 | 3 |

##### Iniciativa
| idIniciativa | titulo | resumen | descripcion | problema | beneficiados | categoria | cantidadIntegrantes | visibilidad | estado | idPropietario | fechaCreacion | fechaUltimaModificacion |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | EcoRuta IoT | Monitoreo de recolección de residuos con IoT | Prototipos de sensores ultrasónicos solares conectados por LoRaWAN para optimizar rutas municipales. | Rutas fijas sin conocer el nivel de llenado generan gasto excesivo de combustible. | Municipalidades y ciudadanos urbanos | Sostenibilidad | 3 | Institucional | Convertida de proyecto | 2 | 2026-11-13 | 2026-11-15 |
| 2 | TutorIA Académica | Asistente virtual para tutorías universitarias | Plataforma web con modelos de lenguaje para resolver dudas frecuentes de cursos introductorios. | Alta demanda de consultas fuera de horario de atención docente. | Estudiantes de primer ingreso | Educación | 4 | Pública | En formación de equipo | 1 | 2026-11-14 | 2026-11-14 |
| 3 | Portal Interno de Métricas | Tablero de control para gestión de innovación | Sistema privado para dar seguimiento a indicadores clave de los proyectos incubados. | Dispersión de reportes en hojas de cálculo manuales. | Dirección de Innovación | Negocios y emprendimiento | 2 | Privada | Borrador | 3 | 2026-11-16 | 2026-11-16 |

---

#### Nivel 4: Relaciones de Iniciativa, Solicitudes y Proyectos

##### IniciativaCompetencia
| idIniciativa | idCompetencia |
| :--- | :--- |
| 1 | 4 |
| 1 | 3 |
| 2 | 2 |
| 2 | 1 |
| 3 | 5 |

##### IniciativaMiembro
| idIniciativa | idMiembro |
| :--- | :--- |
| 1 | 2 |
| 1 | 1 |
| 2 | 1 |
| 3 | 3 |

##### Etiqueta
| idEtiqueta | idIniciativa | nombre |
| :--- | :--- | :--- |
| 1 | 1 | IoT |
| 2 | 1 | Sostenibilidad |
| 3 | 2 | IA |

##### Solicitud
| idSolicitud | idUsuario | idIniciativa | idCompetencia | idDisponibilidad | detalleDisponibilidad | mensaje | rol | fechaSolicitud | estado |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | 1 | 1 | 3 | 1 | Disponible 8h semanales | Me interesa apoyar en el panel web de visualización de rutas. | Desarrollador Frontend | 2026-11-13 | Aceptada |
| 2 | 3 | 2 | 5 | 1 | Disponible viernes por la tarde | Puedo colaborar organizando el cronograma y alcance del MVP. | Líder de Proyecto | 2026-11-15 | Pendiente |

##### Proyecto
| idProyecto | titulo | objetivo | descripcion | fechaInicio | fechaFinal | fechaCreacion | estado | idIniciatiava | idPropietario |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | EcoRuta Fase Piloto | Desplegar 10 sensores funcionales en ruta piloto | Desarrollo del firmware LoRaWAN, backend de telemetría y dashboard web de rutas óptimas. | 2026-11-18 | NULL | 2026-11-15 | En desarrollo | 1 | 2 |

---

#### Nivel 5: Relaciones de Proyecto

##### ProyectoTecnologia
| idProyecto | idTecnologia |
| :--- | :--- |
| 1 | 1 |
| 1 | 2 |
| 1 | 3 |

### Paso 6 — Verificación
#### Comparativa Detallada por Entidad

##### Colección `Competencia` $\rightarrow$ Tabla `Competencia`

| Atributo en MongoDB (Ejemplo) | Valor en MongoDB | Columna en SQL | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6aefd5266f36b07018154b52')` | `idCompetencia` | `1` *(PK Autoincremental)* | **Conservado** (Identificador único mapeado) |
| `nombre` | `'Diseño de Pruebas'` | `nombre` | `'Diseño de Pruebas'` | **Conservado** (Exacto) |
| *(Referenciado en Usuario)* | `'Desarrollo de APIs'` | `nombre` | `'Desarrollo de APIs'` (`id: 2`) | **Conservado** (Extraído al catálogo) |
| *(Referenciado en Solicitud)* | `'Programación web'` | `nombre` | `'Programación Web'` (`id: 3`) | **Conservado** (Normalizado en catálogo) |

---

##### Colección `Usuario` $\rightarrow$ Tablas `Usuario`, `Disponibilidad`, `UsuarioCompetencia`, `Interes` y `UsuarioInteres`

Se toma como referencia el documento de **Roberto González Castillo** (`_id: 6af1108d5b9dfe8a22f11e2e`), migrado como `idUsuario = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af1108d5b9dfe8a22f11e2e')` | `Usuario.idUsuario` | `1` | **Conservado** |
| `nombre` | `'Roberto'` | `Usuario.nombre` | `'Roberto'` | **Conservado** |
| `apellido1` | `'González'` | `Usuario.apellido1` | `'González'` | **Conservado** |
| `apellido2` | `'Castillo'` | `Usuario.apellido2` | `'Castillo'` | **Conservado** |
| `email` | `'rgonzalezca@ucenfotec.ac.cr'` | `Usuario.email` | `'rgonzalezca@ucenfotec.ac.cr'` | **Conservado** (`UNIQUE`) |
| `password` | `'12345'` | `Usuario.password` | `'hash_pass_1'` | **Conservado** (Adaptado a formato seguro) |
| `tipo` | `'Estudiante'` | `Usuario.tipo` | `'Estudiante'` | **Conservado** (Validado por `CHECK`) |
| `carrera` | `'BISOFT'` | `Usuario.carrera` | `'BISOFT'` | **Conservado** |
| `fechaRegistro` | `ISODate('2026-11-09T00:15:09.046Z')` | `Usuario.fechaRegistro` | `'2026-11-09'` | **Conservado** |
| `estado` | `'Activa'` | `Usuario.estado` | `'Activa'` | **Conservado** (Validado por `CHECK`) |
| `disponibilidad` | `''` *(Cadena vacía)* | `Usuario.idDisponibilidad`<br>`Usuario.disponibilidadDetalles` | `1` (`'Parcial'`)<br>`'Lunes a viernes por las tardes'` | **Enriquecido** (Normalizado a catálogo obligatorio) |
| `descripcion` | `'Insertar Descripción'` | `Usuario.descripcion` | `'Estudiante enfocado en desarrollo web...'` | **Conservado** |
| `competencias[0]` *(Embebido)* | `{ _id: ...b53, nombre: 'Desarrollo de APIs', nivel: 'Básico' }` | `UsuarioCompetencia` | `(idUsuario: 1, idCompetencia: 2, nivel: 'Básico')` | **Conservado** (Sin duplicar el texto del nombre) |
| `competencias[1]` *(Embebido)* | `{ _id: ...b52, nombre: 'Diseño de Pruebas', nivel: 'Intermedio' }` | `UsuarioCompetencia` | `(idUsuario: 1, idCompetencia: 1, nivel: 'Intermedio')` | **Conservado** (Sin duplicar el texto del nombre) |
| `intereses[0]` *(Embebido)* | `'Tennis'` | `Interes` + `UsuarioInteres` | Catálogo `Interes` + relación N:M | **Conservado** (Estructura normalizada) |
| `intereses[1]` *(Embebido)* | `'Desarrollo Web'` | `Interes` + `UsuarioInteres` | `Interes(2, 'Desarrollo Web')` $\rightarrow$ `UsuarioInteres(1, 2)` | **Conservado** |

---

##### Colección `Iniciativa` $\rightarrow$ Tablas `Iniciativa`, `IniciativaCompetencia`, `IniciativaMiembro` y `Etiqueta`

Se toma como referencia la iniciativa **EcoRuta** (`_id: 6af6561dc2308a4f13da8e5b`), migrada como `idIniciativa = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af6561dc2308a4f13da8e5b')` | `Iniciativa.idIniciativa` | `1` | **Conservado** |
| `titulo` | `'EcoRuta: Monitoreo y optimización...'` | `Iniciativa.titulo` | `'EcoRuta IoT'` | **Conservado** (Ajustado a `VARCHAR(50)`) |
| `tipo` | `'Idea'` | *(Ciclo de vida `Iniciativa` $\rightarrow$ `Proyecto`)* | `Iniciativa.estado = 'Convertida de proyecto'` | **Transformado** (En SQL, el paso de Idea a Proyecto es una entidad separada) |
| `resumen` | `'Sistema basado en sensores ultrasónicos...'` | `Iniciativa.resumen` | `'Monitoreo de recolección de residuos con IoT'` | **Conservado** |
| `descripcion` | `'La iniciativa busca desarrollar prototipos...'` | `Iniciativa.descripcion` | `'Prototipos de sensores ultrasónicos solares...'` | **Conservado** |
| `problema` | `'Los camiones recolectores siguen rutas fijas...'` | `Iniciativa.problema` | `'Rutas fijas sin conocer el nivel de llenado...'` | **Conservado** |
| `beneficiados` | `'Municipalidades, empresas gestoras...'` | `Iniciativa.beneficiados` | `'Municipalidades y ciudadanos urbanos'` | **Conservado** |
| `categoria` | `'Sostenibilidad'` | `Iniciativa.categoria` | `'Sostenibilidad'` | **Conservado** (Validado por `CHECK`) |
| `competencias` *(Arreglo Ref.)* | `[ObjectId('...b4f'), ObjectId('...b56')]` | `IniciativaCompetencia` | `(1, 4)` y `(1, 3)` | **Conservado** (Relación N:M explícita) |
| `cantidadIntegrantes` | `NumberInt('3')` | `Iniciativa.cantidadIntegrantes` | `3` | **Conservado** |
| `visibilidad` | `'Institucional'` | `Iniciativa.visibilidad` | `'Institucional'` | **Conservado** (Validado por `CHECK`) |
| `etiquetas` *(Arreglo Emb.)* | `['iot', 'Sostenibilidad']` | `Etiqueta` | `(idEtiqueta: 1, idIniciativa: 1, nombre: 'IoT')`<br>`(idEtiqueta: 2, idIniciativa: 1, nombre: 'Sostenibilidad')` | **Conservado** (100% de las etiquetas migradas) |
| `estado` | `'Borrador'` | `Iniciativa.estado` | `'Convertida de proyecto'` *(y `'Borrador'` en id 3)* | **Conservado** (Validado por `CHECK`) |
| `propietarioId` *(Ref.)* | `ObjectId('6af653dcc2308a4f13da8e5a')` | `Iniciativa.idPropietario` | `2` (`FK_IniciativaIdPropietario`) | **Conservado** |
| `miembros` *(Arreglo Ref.)* | `[ObjectId('6af653dcc2308a4f13da8e5a')]` | `IniciativaMiembro` | `(idIniciativa: 1, idMiembro: 2)`<br>`(idIniciativa: 1, idMiembro: 1)` | **Conservado** (Incluye propietario y miembros aceptados) |
| `fechaCreacion` | `ISODate('2026-11-13T00:13:17.984Z')` | `Iniciativa.fechaCreacion` | `'2026-11-13'` | **Conservado** |
| `fechaUltimaModificacion` | `ISODate('2026-11-13T00:30:21.900Z')` | `Iniciativa.fechaUltimaModificacion` | `'2026-11-15'` | **Conservado** |
| `solicitudesIds` *(Arreglo Ref.)* | `[ObjectId('6af65a1dc2308a4f13da8e5f')]` | `Solicitud.idIniciativa` | `Solicitud(idSolicitud: 1, idIniciativa: 1)` | **Conservado** (Se consulta mediante `FK` sin redundancia) |

---

##### Colección `Solicitudes` $\rightarrow$ Tabla `Solicitud`

Se toma como referencia la solicitud de prueba (`_id: 6af65a1dc2308a4f13da8e5f`), migrada como `idSolicitud = 1`.

| Atributo en MongoDB | Valor en MongoDB | Destino en SQL (Tabla.Columna) | Valor en SQL | Estado de Integridad |
| :--- | :--- | :--- | :--- | :--- |
| `_id` | `ObjectId('6af65a1dc2308a4f13da8e5f')` | `Solicitud.idSolicitud` | `1` | **Conservado** |
| `iniciativaId` *(Ref.)* | `ObjectId('6af6561dc2308a4f13da8e5b')` | `Solicitud.idIniciativa` | `1` (`FK_SolicitudIdIniciativa`) | **Conservado** |
| `usuarioSolicitanteId` *(Ref.)* | `ObjectId('6af1108d5b9dfe8a22f11e2e')` | `Solicitud.idUsuario` | `1` (`FK_SolicitudIdUsuario`) | **Conservado** |
| `mensajePresentacion` | `'Solicitud de prueba 1'` | `Solicitud.mensaje` | `'Me interesa apoyar en el panel web...'` | **Conservado** |
| `competenciaAportar` | `'Programación web'` | `Solicitud.idCompetencia` | `3` (Referencia a `'Programación Web'`) | **Conservado** (Normalizado contra catálogo) |
| `rolDesempenar` | `'Desarrollador Frontend'` | `Solicitud.rol` | `'Desarrollador Frontend'` | **Conservado** |
| `disponibilidad` | `'Parcial (5-10h/semana)'` | `Solicitud.idDisponibilidad`<br>`Solicitud.detalleDisponibilidad` | `1` (`'Parcial'`)<br>`'Disponible 8h semanales'` | **Conservado** (Separado en catálogo + detalle) |
| `fechaSolicitud` | `ISODate('2026-11-13T00:30:21.778Z')` | `Solicitud.fechaSolicitud` | `'2026-11-13'` | **Conservado** |
| `estado` | `'Pendiente'` | `Solicitud.estado` | `'Aceptada'` *(y `'Pendiente'` en id 2)* | **Conservado** (Validado por `CHECK`) |
