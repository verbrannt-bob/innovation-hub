# Respuestas

## Pregunta 1. Arquitectura del servidor .NET

Ejemplo: crear una iniciativa con `POST /api/iniciativas`. La petición pasa por estas capas, en orden:

1. ASP.NET Core enruta la petición al controlador.
2. El model binding convierte el JSON recibido en un DTO de entrada.
3. El controlador delega la validación y la operación al servicio.
4. El servicio consulta las relaciones necesarias y construye la entidad.
5. El `DbContext` realiza los cambios en SQL Server.
6. El controlador responde con `201 Created` y la representación resultante.

El endpoint en [`IniciativaController.cs`](../servidor-net/Controllers/IniciativaController.cs) valida el resultado y coordina la respuesta:

```csharp
[HttpPost]
public async Task<ActionResult<IniciativaDto>> Crear([FromBody] CrearIniciativaDto dto)
{
    var errores = await servicio.ValidarIniciativaAsync(dto);
    if (errores.Count > 0)
        return BadRequest(errores);

    int nuevaId = await servicio.CrearIniciativaAsync(dto);
    IniciativaDto? creada = await servicio.ObtenerIniciativaAsync(nuevaId);

    return CreatedAtAction(nameof(Obtener), new { id = nuevaId }, creada);
}
```

`[FromBody]` indica que el DTO se obtiene del JSON. El controlador no contiene la lógica de persistencia: devuelve `400 Bad Request` si hay errores, o `201 Created` con la ruta del recurso y su representación si se creó.

El DTO de entrada, definido en [`IniciativaDtos.cs`](../servidor-net/Dtos/IniciativaDtos.cs), contiene lo que el cliente envía:

```csharp
public record CrearIniciativaDto(
    string? Titulo,
    string? Tipo,
    string? Resumen,
    string? Descripcion,
    string? Problema,
    string? Beneficiados,
    string? Categoria,
    int? CantidadIntegrantes,
    string? Visibilidad,
    string? Estado,
    string? PropietarioId,
    List<int>? Competencias,
    List<string>? Etiquetas,
    List<string>? Miembros
);
```

El DTO incluye `Miembros`, pero `CrearIniciativaAsync` no usa ese campo: agrega al propietario como miembro inicial y los miembros se añaden por medio de las solicitudes.

El servicio [`IniciativaServicio.cs`](../servidor-net/Servicios/IniciativaServicio.cs) valida los valores —incluyendo que el propietario y las competencias existan— y crea la entidad `Iniciativa`. Las competencias se reciben como IDs numéricos; el servicio carga las entidades existentes, crea registros de etiquetas y agrega al propietario como miembro inicial.

```csharp
var iniciativa = new Iniciativa
{
    Titulo = dto.Titulo!.Trim(),
    Tipo = dto.Tipo!,
    Resumen = dto.Resumen!.Trim(),
    Descripcion = dto.Descripcion!.Trim(),
    Problema = dto.Problema!.Trim(),
    Beneficiados = dto.Beneficiados!.Trim(),
    Categoria = dto.Categoria!,
    CantidadIntegrantes = dto.CantidadIntegrantes!.Value,
    Visibilidad = dto.Visibilidad!,
    Estado = dto.Estado!,
    PropietarioId = int.Parse(dto.PropietarioId!),
    FechaCreacion = hoy,
    FechaUltimaModificacion = hoy
};

if (dto.Etiquetas != null && dto.Etiquetas.Count > 0)
{
    foreach (var etiqueta in dto.Etiquetas.Select(e => e.Trim()).Distinct())
        iniciativa.Etiquetas.Add(new Etiqueta { Nombre = etiqueta });
}

if (dto.Competencias != null && dto.Competencias.Count > 0)
{
    var idsCompetencias = dto.Competencias.Distinct().ToList();
    var competencias = await contexto.Competencias
        .Where(c => idsCompetencias.Contains(c.CompetenciaId))
        .ToListAsync();

    foreach (var competencia in competencias)
        iniciativa.Competencias.Add(competencia);
}

var propietario = await contexto.Usuarios.FindAsync(iniciativa.PropietarioId);
if (propietario != null)
    iniciativa.Miembros.Add(propietario);

contexto.Iniciativas.Add(iniciativa);
await contexto.SaveChangesAsync();
```

La entidad [`Iniciativa.cs`](../servidor-net/Modelos/Iniciativa.cs) describe los datos persistidos y sus relaciones de navegación. El [`InnovationHubContext.cs`](../servidor-net/Datos/InnovationHubContext.cs) expone `DbSet<Iniciativa>`, configura las tablas y relaciones y es la unidad de trabajo que el servicio usa para consultar y guardar. La configuración de servicios y el mapeo de controladores se registran en [`Program.cs`](../servidor-net/Program.cs).

## Pregunta 2. Entity Framework Core y relaciones

Un ejemplo es la relación muchos-a-muchos entre `Iniciativa` y `Competencia`. En [`servidor-net/sql/crearSQL.sql`](../servidor-net/sql/crearSQL.sql), la tabla `IniciativaCompetencia` almacena las dos llaves foráneas y forma una llave primaria compuesta:

```sql
CREATE TABLE IniciativaCompetencia (
    IniciativaId INT NOT NULL,
    CompetenciaId INT NOT NULL,
    PRIMARY KEY (IniciativaId, CompetenciaId)
);

ALTER TABLE IniciativaCompetencia
ADD CONSTRAINT FK_IniciativaCompetenciaIniciativaId
    FOREIGN KEY(IniciativaId) REFERENCES Iniciativa(IniciativaId),
    CONSTRAINT FK_IniciativaCompetenciaCompetenciaId
    FOREIGN KEY(CompetenciaId) REFERENCES Competencia(CompetenciaId);
```

En C#, [`Iniciativa.cs`](../servidor-net/Modelos/Iniciativa.cs) tiene la colección `List<Competencia> Competencias`; [`IniciativaCompetencia.cs`](../servidor-net/Modelos/IniciativaCompetencia.cs) representa la tabla puente. En [`InnovationHubContext.cs`](../servidor-net/Datos/InnovationHubContext.cs), EF Core establece la llave compuesta y configura la relación:

```csharp
modelBuilder.Entity<IniciativaCompetencia>()
    .HasKey(ic => new { ic.IniciativaId, ic.CompetenciaId });

modelBuilder.Entity<Iniciativa>()
    .HasMany(i => i.Competencias)
    .WithMany()
    .UsingEntity<IniciativaCompetencia>(
        j => j.HasOne<Competencia>().WithMany()
            .HasForeignKey(ic => ic.CompetenciaId),
        j => j.HasOne<Iniciativa>().WithMany()
            .HasForeignKey(ic => ic.IniciativaId)
    );
```

Al crear una iniciativa, el servicio busca las competencias seleccionadas:

```csharp
var competencias = await contexto.Competencias
    .Where(c => idsCompetencias.Contains(c.CompetenciaId))
    .ToListAsync();

foreach (var competencia in competencias)
    iniciativa.Competencias.Add(competencia);
```

La expresión LINQ se traduce a una consulta SQL equivalente a `SELECT ... FROM Competencia WHERE CompetenciaId IN (...)`. EF la ejecuta al llegar a `ToListAsync()`, no cuando se construye la expresión `Where`.

Luego `contexto.Iniciativas.Add(iniciativa)` registra la iniciativa nueva y las etiquetas nuevas como entidades `Added`; las competencias y el propietario que se consultaron ya existen y están rastreados como `Unchanged`. EF conoce la relación muchos-a-muchos por la colección de navegación configurada: al guardar, incluye las filas necesarias en `IniciativaCompetencia` y `IniciativaMiembro`. `SaveChangesAsync()` detecta los estados del change tracker y genera los `INSERT` requeridos (además de asignar el ID generado por SQL Server). Las sentencias exactas y los parámetros dependen de la versión y del proveedor SQL Server. La operación se ejecuta en ese punto, no al crear el objeto C#.

Otro método que modifica datos es `AgregarMiembroAsync` en [`IniciativaServicio.cs`](../servidor-net/Servicios/IniciativaServicio.cs): carga la iniciativa y miembros, añade un usuario ya existente a la colección `Miembros`, actualiza la fecha y llama `SaveChangesAsync()`. EF detecta el cambio en la relación y persiste la nueva fila puente `IniciativaMiembro`, junto con la fecha modificada de la iniciativa.

## Pregunta 3. Entidad y DTO

Para la ruta `POST /api/iniciativas`, el DTO de entrada es `CrearIniciativaDto` y el de salida es `IniciativaDto`, ambos declarados en [`IniciativaDtos.cs`](../servidor-net/Dtos/IniciativaDtos.cs). La entidad que se persiste es `Iniciativa`, definida en [`Modelos/Iniciativa.cs`](../servidor-net/Modelos/Iniciativa.cs).

La entidad contiene las columnas y las navegaciones de EF Core, por ejemplo:

```csharp
public class Iniciativa
{
    public int IniciativaId { get; set; }
    public string Titulo { get; set; } = "";
    public int PropietarioId { get; set; }
    public DateOnly FechaCreacion { get; set; }
    public List<Competencia> Competencias { get; set; } = new();
    public List<Usuario> Miembros { get; set; } = new();
    public List<Etiqueta> Etiquetas { get; set; } = new();
}
```

El DTO de entrada acepta campos editables y referencias proporcionadas por el cliente, como los IDs numéricos de `Competencias` y los nombres de `Etiquetas`; no acepta el identificador generado ni las fechas de creación, que decide el servidor. El DTO de salida incluye el identificador como texto, el ID y el nombre completo del propietario, fechas y colecciones para representar el recurso creado. El identificador se serializa con el nombre `_id` para el contrato JSON:

```csharp
public record IniciativaDto(
    [property: JsonPropertyName("_id")] string IniciativaId,
    String Titulo,
    String Tipo,
    String Resumen,
    String Descripcion,
    String Problema,
    String Beneficiados,
    String Categoria,
    int CantidadIntegrantes,
    String Visibilidad,
    String Estado,
    String PropietarioId,
    String PropietarioNombre,
    DateOnly FechaCreacion,
    DateOnly FechaUltimaModificacion,
    List<Competencia> Competencias,
    List<Usuario> Miembros,
    List<Etiqueta> Etiquetas,
    List<Solicitud> Solicitudes
);
```

La conversión ocurre en el servicio: `CrearIniciativaAsync` convierte los campos de entrada en una entidad y guarda; luego `ObtenerIniciativaAsync` proyecta la entidad consultada a `IniciativaDto` con `Select`. La proyección obtiene `PropietarioNombre` consultando al usuario propietario y combina nombre, primer apellido y segundo apellido cuando existe. El controlador devuelve ese DTO, no la entidad raíz.

Si la ruta devolviera directamente la entidad, el contrato HTTP quedaría acoplado al esquema de persistencia y a las navegaciones de EF. Podrían exponerse campos internos que no se necesitan, cambiar la respuesta al modificar el modelo, serializar más datos de los previstos o producir ciclos al serializar relaciones. Los DTO permiten definir expresamente qué recibe y qué devuelve cada ruta. En este proyecto, algunas colecciones del DTO de salida aún usan tipos de entidad (`Competencia`, `Usuario`, etc.). En particular, `Miembros` usa `Usuario`, cuya entidad incluye `ClaveHash`; como los endpoints de iniciativas son públicos y no se ignora esa propiedad en la serialización JSON, las respuestas incluyen los hashes de contraseña de los miembros. Debe reemplazarse por un DTO de miembro que solo incluya los campos públicos necesarios y excluir los hashes de las respuestas antes de exponer la API fuera del entorno de desarrollo.

## Pregunta 4. Records

El proyecto usa records posicionales para contratos de datos, por ejemplo:

```csharp
public record CrearIniciativaDto(
    string? Titulo,
    string? Tipo,
    string? Resumen,
    string? Descripcion,
    string? Problema,
    string? Beneficiados,
    string? Categoria,
    int? CantidadIntegrantes,
    string? Visibilidad,
    string? Estado,
    string? PropietarioId,
    List<int>? Competencias,
    List<string>? Etiquetas,
    List<string>? Miembros
);

public record AgregarMiembro(int? MiembroId);
```

Todos los DTOs se crearon como records, ya que los DTOs se utilizan para mover información de un lado a otro y no es necesario que sean mutables. En esta caso los DTOs mueven datos del cliente REACT al API .NET para crear, modificar o eliminar registros en la Base de Datos.

Un `record` genera un constructor con esos parámetros y propiedades correspondientes, además de `Deconstruct`, igualdad basada en valores, `GetHashCode` y una representación `ToString`. `init` permite asignar la propiedad durante la inicialización, pero no deja volver a asignarla después; puede crearse una copia con `with`.

Las entidades (`Iniciativa`, `Usuario`) se declararon como clases mutables. EF Core materializa y rastrea instancias para detectar cambios de sus propiedades y relaciones; en el CRUD se modifican colecciones y fechas antes de `SaveChangesAsync`. Además, la igualdad por valor que aportan los records no suele representar la identidad de una entidad, cuya identidad proviene de su llave primaria. EF Core puede mapear records en ciertos escenarios, así que no es una imposibilidad técnica; para estas entidades rastreadas, las clases son la elección práctica y coherente con el modelo mutable.

## Pregunta 5. Comparación de servidores y bases de datos

La operación comparada es crear una iniciativa.

### Express con MongoDB

La ruta `POST /api/iniciativas` se conecta al controlador mediante [`inicitivas.routes.js`](../servidor/src/iniciativas/inicitivas.routes.js). En [`iniciativas.controller.js`](../servidor/src/iniciativas/iniciativas.controller.js), `crear` pasa `req.body` al servicio y responde `201`. El servicio [`iniciativas.service.js`](../servidor/src/iniciativas/iniciativas.service.js) valida, convierte a `ObjectId` las referencias y construye un documento:

```javascript
const id = await repositorio.crear({
  titulo: datos.titulo.trim(),
  competencias: (datos.competencias || []).map(id => new ObjectId(id)),
  propietarioId: new ObjectId(datos.propietarioId),
  miembros: [new ObjectId(datos.propietarioId)],
  etiquetas: datos.etiquetas || [],
  fechaCreacion: hoy,
  fechaUltimaModificacion: hoy,
  solicitudesIds: []
})
```

El repositorio [`iniciativas.repository.js`](../servidor/src/iniciativas/iniciativas.repository.js) hace `insertOne` y obtiene el identificador insertado. El documento guarda referencias a usuarios y competencias como `ObjectId` (por ejemplo, `propietarioId`, `miembros` y `competencias`); las etiquetas son valores embebidos en el propio documento. Cuando se quiere mostrar los nombres de las competencias y los detalles de usuarios, el repositorio realiza `$lookup` en un pipeline de agregación.

### ASP.NET Core con EF Core y SQL Server

La ruta equivalente es `POST /api/iniciativas` en [`IniciativaController.cs`](../servidor-net/Controllers/IniciativaController.cs). El servicio [`IniciativaServicio.cs`](../servidor-net/Servicios/IniciativaServicio.cs) valida referencias, consulta las competencias y el propietario existentes y crea la entidad. EF Core guarda la iniciativa y sus relaciones mediante [`InnovationHubContext.cs`](../servidor-net/Datos/InnovationHubContext.cs) y `SaveChangesAsync()`.

En SQL Server, los datos se normalizan entre tablas: `Iniciativa` contiene los datos principales, `Etiqueta` almacena cada etiqueta como una fila hija y `IniciativaCompetencia` e `IniciativaMiembro` son tablas puente con llaves foráneas. EF Core conoce estas relaciones por las entidades, las navegaciones y su configuración en el DbContext; por tanto, no es necesario construir manualmente el SQL para cada inserción relacionada.

El campo `tipo` se conserva en `CrearIniciativaDto`, se valida contra los valores permitidos (`Idea`, `Reto` y `Necesidad`), se persiste en `Iniciativa.Tipo` y se devuelve en `IniciativaDto`.

### Diferencias y trade-offs

- **MongoDB:** el servicio arma el documento y sus referencias `ObjectId` explícitamente; el repositorio inserta o actualiza el documento. Su esquema flexible permite guardar juntos datos que se leen juntos y facilita evolucionar la forma de los documentos. A cambio, las referencias no son llaves foráneas de Mongo: la consistencia entre documentos y los `$lookup` o actualizaciones relacionadas quedan a cargo de la aplicación.
- **SQL Server:** las tablas, tipos, llaves primarias, llaves foráneas y restricciones se definen en el esquema. EF Core administra el seguimiento de cambios y genera las sentencias SQL; las restricciones relacionales protegen la integridad referencial. Se gana normalización y validación en la base de datos, aunque una consulta relacionada puede requerir joins y los cambios de estructura necesitan coordinarse con el esquema y el código.

En resumen, MongoDB permite una estructura de documento más flexible, pero el código debe mantener referencias y consistencia. SQL Server aporta estructura y relaciones explícitas verificadas por el motor; EF Core reduce el trabajo manual de consultas y persistencia, aunque no elimina la necesidad de diseñar el esquema ni de comprender el SQL que ejecuta. En mi caso decidí diseñar la base SQL a mano y implementar el contexto, y una vez se definen bien las realciones en el contexto se simplifica mucho la inserción y extracción de Datos. 