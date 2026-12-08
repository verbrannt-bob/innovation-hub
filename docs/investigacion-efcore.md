# Investigación Técnica: Entity Framework Core

## 1. Datos relacionados: Proyección con `Select` vs. Carga con `Include` y el rol de `AsNoTracking`

De acuerdo con la documentación oficial sobre carga de datos relacionados (*Loading Related Data*), EF Core ofrece distintas estrategias para recuperar entidades y sus relaciones:

* **Carga diligente (`Include` / `ThenInclude`):** Trae las entidades principales junto con las entidades navegacionales completas desde la base de datos en una o varias consultas SQL (mediante `LEFT JOIN` o `AsSplitQuery()`). Materializa instancias completas rastreadas por el `DbContext`.
  * *Cuándo conviene:* Cuando se necesita recuperar la entidad completa para modificarla posteriormente y guardar cambios (`SaveChanges()`), o cuando se requiere toda la estructura de los objetos relacionados.
* **Proyección (`Select`):** Permite moldear la consulta directamente hacia un DTO (*Data Transfer Object*) o tipo anónimo, trayendo **únicamente las columnas exactas** que se necesitan en el `SELECT` de SQL.
  * *Cuándo conviene:* En endpoints de solo lectura (`GET`), APIs REST que transforman datos a un contrato JSON específico, o cuando las tablas tienen columnas pesadas (como `Descripcion VARCHAR(1024)`) que no se necesitan en ese momento.

### El papel de `AsNoTracking()`
Por defecto, EF Core rastrea (*tracking*) todas las entidades cargadas para detectar cambios en memoria. El método `.AsNoTracking()` desactiva el *Change Tracker* para esa consulta, reduciendo drásticamente el consumo de memoria y CPU. **Nota:** Las proyecciones con `Select` hacia DTOs (que no devuelven tipos de entidad) automáticamente no son rastreadas, pero usar `AsNoTracking()` es indispensable cuando se usan consultas con `Include` de solo lectura.

### Aplicación práctica: `GET /api/usuarios/{id}`
Para reconstruir el JSON esperado por Express sin traer columnas innecesarias (como `ClaveHash` o `Detalles` redundantes), **conviene usar proyección con `Select`** en lugar de `Include`:

```csharp
var usuarioDto = await context.Usuarios
    .Where(u => u.UsuarioId == id)
    .Select(u => new UsuarioDetalleDto
    {
        _id = u.UsuarioId.ToString(),
        Nombre = u.Nombre,
        Apellido1 = u.Apellido1,
        Email = u.Email,
        Disponibilidad = u.Disponibilidad.Nombre + 
            (u.DisponibilidadDetalles != null ? $" ({u.DisponibilidadDetalles})" : ""),
        Competencias = u.UsuarioCompetencias.Select(uc => new CompetenciaUsuarioDto
        {
            _id = uc.CompetenciaId.ToString(),
            Nombre = uc.Competencia.Nombre,
            Nivel = uc.Nivel
        }).ToList(),
        Intereses = u.UsuarioIntereses.Select(ui => ui.Interes.Nombre).ToList()
    })
    .FirstOrDefaultAsync();
```
*(Si hubiéramos usado `.Include(u => u.UsuarioCompetencias).ThenInclude(uc => uc.Competencia)` con `.AsNoTracking()`, EF Core habría traído todas las columnas de `Usuario`, `UsuarioCompetencia` y `Competencia` generando un producto cartesiano en los `JOIN` para luego descartar campos en memoria).*

---

## 2. Relaciones Muchos a Muchos ($N:M$) con datos propios

Según la documentación oficial (*Many-to-many relationships*), EF Core permite modelar relaciones $N:M$ de dos formas:

1. **Tabla intermedia sin clase de entidad (Skip Navigations):** EF Core gestiona de forma transparente la tabla puente en la base de datos mediante propiedades de navegación directas (ej. `ICollection<Competencia>` dentro de `Iniciativa` y viceversa).
   * *Cuándo basta:* Cuando la tabla intermedia **únicamente** contiene las dos llaves foráneas (`FK`) que forman su llave primaria compuesta, sin atributos adicionales propios de la relación.
2. **Entidad intermedia explícita (Clase puente):** Se crea una clase C# dedicada que representa la tabla intermedia y se descompone la relación $N:M$ en dos relaciones $1:N$.
   * *Cuándo hace falta:* Cuando la relación entre ambas entidades tiene **atributos propios** (metadatos como fechas, estados o niveles) que no pertenecen a ninguna de las dos entidades por separado.

### Caso concreto en `DBInnovationHub`

* **Sin clase intermedia (`IniciativaCompetencia` e `IniciativaMiembro`):**
  La tabla `IniciativaCompetencia` solo posee `(IniciativaId, CompetenciaId)`. En EF Core basta con configurar `HasMany().WithMany().UsingEntity("IniciativaCompetencia")`, permitiendo navegar directamente con `iniciativa.Competencias` sin crear una clase `IniciativaCompetencia.cs`.
* **Con entidad intermedia explícita (`UsuarioCompetencia`):**
  La relación entre `Usuario` y `Competencia` contiene la columna **`Nivel`** (`'Básico'`, `'Intermedio'`, `'Avanzado'`). Dado que el nivel depende tanto del usuario como de la competencia específica, **es obligatorio crear la entidad intermedia `UsuarioCompetencia`**:

```csharp
public class UsuarioCompetencia
{
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }

    public int CompetenciaId { get; set; }
    public Competencia Competencia { get; set; }

    // Dato propio de la relación N:M
    public string Nivel { get; set; } 
}
```

---

## 3. Paginación en la base de datos (`Skip` y `Take`)

De acuerdo con la documentación oficial (*Pagination*), paginar conjuntos grandes de datos requiere delegar el recorte directamente al motor de base de datos relacional antes de transferir los registros por la red.

### ¿Qué hacen `Skip` y `Take` y qué SQL generan?
* **`.Skip(n)`:** Omite los primeros $n$ registros del conjunto ordenado.
* **`.Take(m)`:** Toma únicamente los siguientes $m$ registros (el tamaño de página).
* **SQL generado (SQL Server):** Cuando se combinan con un `OrderBy` (requisito indispensable para resultados deterministas), EF Core traduce `Skip` y `Take` a la cláusula estándar ANSI SQL **`OFFSET ... ROWS FETCH NEXT ... ROWS ONLY`**:

```csharp
// Consulta LINQ en EF Core (Página 2, 10 iniciativas por página)
var pagina = await context.Iniciativas
    .AsNoTracking()
    .OrderByDescending(i => i.FechaCreacion)
    .Skip(10)
    .Take(10)
    .ToListAsync();
```
```sql
-- SQL generado por EF Core para SQL Server:
SELECT [i].[IniciativaId], [i].[Titulo], [i].[Resumen], ...
FROM [Iniciativa] AS [i]
ORDER BY [i].[FechaCreacion] DESC
OFFSET @__p_0 ROWS FETCH NEXT @__p_1 ROWS ONLY;
```

### ¿Por qué no se debe paginar en memoria?
Si se ejecuta `.ToListAsync()` (o se convierte a `IEnumerable`) **antes** de aplicar `Skip` y `Take`:
1. **Sobrecarga de red y base de datos:** SQL Server lee y transfiere el 100% de las filas de la tabla (miles o millones de registros con columnas `VARCHAR(1024)`) hacia el servidor web.
2. **Agotamiento de memoria RAM y CPU:** El servidor Express/.NET debe materializar todos los objetos en memoria solo para descartar el 99% de ellos, degradando la latencia y provocando caídas por *OutOfMemoryException* bajo concurrencia.