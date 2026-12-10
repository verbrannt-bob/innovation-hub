using servidor_net.Dtos;
using servidor_net.Datos;
using servidor_net.Utilidades;
using servidor_net.Modelos;
using servidor_net.Constantes;
using Microsoft.EntityFrameworkCore;

namespace servidor_net.Servicios;

public class IniciativaServicio
{
    private InnovationHubContext contexto;
    private UsuarioServicio usuarios;

    public IniciativaServicio(InnovationHubContext contexto, UsuarioServicio usuarios)
    {
        this.contexto = contexto;
        this.usuarios = usuarios;
    }

    //Get
    public async Task<List<IniciativaDto>> ListarIniciativasAsync()
    {
        return await contexto.Iniciativas
            .OrderBy(i => i.Titulo)
            .Select(i => new IniciativaDto(
                i.IniciativaId.ToString(),
                i.Titulo,
                i.Tipo,
                i.Resumen,
                i.Descripcion,
                i.Problema,
                i.Beneficiados,
                i.Categoria,
                i.CantidadIntegrantes,
                i.Visibilidad,
                i.Estado,
                i.PropietarioId.ToString(),
                contexto.Usuarios
                    .Where(u => u.UsuarioId == i.PropietarioId)
                    .Select(u => u.Nombre + " " + u.Apellido1 +
                        (u.Apellido2 == null || u.Apellido2 == "" ? "" : " " + u.Apellido2))
                    .FirstOrDefault() ?? string.Empty,
                i.FechaCreacion,
                i.FechaUltimaModificacion,
                i.Competencias.ToList(),
                i.Miembros.ToList(),
                i.Etiquetas.ToList(),
                i.Solicitudes.ToList()
            ))
            .ToListAsync();
    }

    public async Task<IniciativaDto?> ObtenerIniciativaAsync(int id)
    {
        return await contexto.Iniciativas
            .Where(i => i.IniciativaId == id)
            .Select(i => new IniciativaDto(
                i.IniciativaId.ToString(),
                i.Titulo,
                i.Tipo,
                i.Resumen,
                i.Descripcion,
                i.Problema,
                i.Beneficiados,
                i.Categoria,
                i.CantidadIntegrantes,
                i.Visibilidad,
                i.Estado,
                i.PropietarioId.ToString(),
                contexto.Usuarios
                    .Where(u => u.UsuarioId == i.PropietarioId)
                    .Select(u => u.Nombre + " " + u.Apellido1 +
                        (u.Apellido2 == null || u.Apellido2 == "" ? "" : " " + u.Apellido2))
                    .FirstOrDefault() ?? string.Empty,
                i.FechaCreacion,
                i.FechaUltimaModificacion,
                i.Competencias.ToList(),
                i.Miembros.ToList(),
                i.Etiquetas.ToList(),
                i.Solicitudes.ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<Dictionary<string, string>> ValidarIniciativaAsync(CrearIniciativaDto dto)
    {
        var errores = new Dictionary<string, string>();

        // 1. Validación de textos y longitudes según SQL
        if (dto.Titulo == null || dto.Titulo.Trim().Length < 2)
            errores["Titulo"] = "Escriba un título de al menos 2 caracteres.";
        else if (dto.Titulo.Trim().Length > 50)
            errores["Titulo"] = "El título no puede exceder los 50 caracteres.";

        if (string.IsNullOrWhiteSpace(dto.Resumen))
            errores["Resumen"] = "El resumen es obligatorio.";
        else if (dto.Resumen.Length > 512)
            errores["Resumen"] = "El resumen no puede exceder los 512 caracteres.";

        if (string.IsNullOrWhiteSpace(dto.Descripcion))
            errores["Descripcion"] = "La descripción es obligatoria.";
        else if (dto.Descripcion.Length > 1024)
            errores["Descripcion"] = "La descripción no puede exceder los 1024 caracteres.";

        if (string.IsNullOrWhiteSpace(dto.Problema))
            errores["Problema"] = "El problema es obligatorio.";
        else if (dto.Problema.Length > 512)
            errores["Problema"] = "El problema no puede exceder los 512 caracteres.";

        if (string.IsNullOrWhiteSpace(dto.Beneficiados))
            errores["Beneficiados"] = "Los beneficiados son obligatorios.";
        else if (dto.Beneficiados.Length > 512)
            errores["Beneficiados"] = "Los beneficiados no pueden exceder los 512 caracteres.";

        if (dto.CantidadIntegrantes is null || dto.CantidadIntegrantes < 1)
            errores["CantidadIntegrantes"] = "La cantidad de integrantes debe ser al menos 1.";

        // 2. Validación de CHECK Constraints
        if (string.IsNullOrWhiteSpace(dto.Tipo) || !ConstantesIniciativa.TiposValidos.Contains(dto.Tipo))
            errores["Tipo"] = $"Tipo inválido. Valores permitidos: {string.Join(", ", ConstantesIniciativa.TiposValidos)}.";

        if (string.IsNullOrWhiteSpace(dto.Categoria) || !ConstantesIniciativa.CategoriasValidas.Contains(dto.Categoria))
            errores["Categoria"] = $"Categoría inválida. Valores permitidos: {string.Join(", ", ConstantesIniciativa.CategoriasValidas)}.";

        if (string.IsNullOrWhiteSpace(dto.Visibilidad) || !ConstantesIniciativa.VisibilidadesValidas.Contains(dto.Visibilidad))
            errores["Visibilidad"] = $"Visibilidad inválida. Valores permitidos: {string.Join(", ", ConstantesIniciativa.VisibilidadesValidas)}.";

        if (string.IsNullOrWhiteSpace(dto.Estado) || !ConstantesIniciativa.EstadosValidos.Contains(dto.Estado))
            errores["Estado"] = $"Estado inválido. Valores permitidos: {string.Join(", ", ConstantesIniciativa.EstadosValidos)}.";

        // 3. Validación de Propietario (también será el miembro inicial)
        if (!int.TryParse(dto.PropietarioId, out int propietarioId) || propietarioId < 1)
        {
            errores["PropietarioId"] = "Indique quién propone la iniciativa.";
        }
        else if (!await usuarios.ExisteUsuarioAsync(propietarioId))
        {
            errores["PropietarioId"] = "El propietario especificado no existe.";
        }

        // 4. Validación de Etiquetas (VARCHAR(25) NOT NULL)
        if (dto.Etiquetas != null && dto.Etiquetas.Count > 0)
        {
            if (dto.Etiquetas.Any(e => string.IsNullOrWhiteSpace(e)))
                errores["Etiquetas"] = "Las etiquetas no pueden estar vacías.";
            else if (dto.Etiquetas.Any(e => e.Trim().Length > 25))
                errores["Etiquetas"] = "Cada etiqueta puede tener un máximo de 25 caracteres.";
        }

        // 5. Validación de Competencias (FK hacia Competencia)
        // 5. Validación de Competencias (solo si se enviaron)
        // Replace lines 133-144 in IniciativaServicio.cs:
        if (dto.Competencias != null && dto.Competencias.Count > 0)
        {
            var idsUnicos = dto.Competencias.ToHashSet();
            if (idsUnicos.Any(id => id < 1))
                errores["Competencias"] = "Uno o más IDs de competencias tienen formato inválido.";
            else
            {
                int existentes = await contexto.Competencias
                    .CountAsync(c => idsUnicos.Contains(c.CompetenciaId));

                if (existentes != idsUnicos.Count)
                    errores["Competencias"] = "Una o más competencias seleccionadas no existen.";
            }
        }

        return errores;
    }

    public async Task<int> CrearIniciativaAsync(CrearIniciativaDto dto)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);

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

        // 1. Etiquetas: se crean como registros nuevos en la tabla Etiqueta
        if (dto.Etiquetas != null && dto.Etiquetas.Count > 0)
        {
            foreach (var etiqueta in dto.Etiquetas.Select(e => e.Trim()).Distinct())
            {
                iniciativa.Etiquetas.Add(new Etiqueta { Nombre = etiqueta });
            }
        }

        // 2. Competencias: se cargan del contexto para insertar solo en IniciativaCompetencia
        if (dto.Competencias != null && dto.Competencias.Count > 0)
        {
            var idsCompetencias = dto.Competencias.Distinct().ToList();
            var competencias = await contexto.Competencias
                .Where(c => idsCompetencias.Contains(c.CompetenciaId))
                .ToListAsync();

            foreach (var competencia in competencias)
            {
                iniciativa.Competencias.Add(competencia);
            }
        }

        // 3. Miembros: se carga el propietario para insertar solo en IniciativaMiembro
        var propietario = await contexto.Usuarios.FindAsync(iniciativa.PropietarioId);
        if (propietario != null)
        {
            iniciativa.Miembros.Add(propietario);
        }

        contexto.Iniciativas.Add(iniciativa);
        await contexto.SaveChangesAsync();

        return iniciativa.IniciativaId;
    }

    public async Task<Dictionary<string, string>> ValidarActualizarIniciativaAsync(
        int iniciativaId,
        ActualizarIniciativaDto dto)
    {
        var iniciativa = await contexto.Iniciativas
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
            return new Dictionary<string, string>
            {
                ["IniciativaId"] = "La iniciativa especificada no existe."
            };

        var dtoParaValidar = new CrearIniciativaDto(
            dto.Titulo,
            dto.Tipo,
            dto.Resumen,
            dto.Descripcion,
            dto.Problema,
            dto.Beneficiados,
            dto.Categoria,
            dto.CantidadIntegrantes,
            dto.Visibilidad,
            dto.Estado,
            iniciativa.PropietarioId.ToString(),
            dto.Competencias,
            dto.Etiquetas,
            null
        );

        return await ValidarIniciativaAsync(dtoParaValidar);
    }

    public async Task<bool> ActualizarIniciativaAsync(int iniciativaId, ActualizarIniciativaDto dto)
    {
        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Competencias)
            .Include(i => i.Etiquetas)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
            return false;

        iniciativa.Titulo = dto.Titulo!.Trim();
        iniciativa.Tipo = dto.Tipo!;
        iniciativa.Resumen = dto.Resumen!.Trim();
        iniciativa.Descripcion = dto.Descripcion!.Trim();
        iniciativa.Problema = dto.Problema!.Trim();
        iniciativa.Beneficiados = dto.Beneficiados!.Trim();
        iniciativa.Categoria = dto.Categoria!;
        iniciativa.CantidadIntegrantes = dto.CantidadIntegrantes!.Value;
        iniciativa.Visibilidad = dto.Visibilidad!;
        iniciativa.Estado = dto.Estado!;
        iniciativa.FechaUltimaModificacion = DateOnly.FromDateTime(DateTime.Now);

        if (dto.Competencias != null)
        {
            iniciativa.Competencias.Clear();
            var competencias = await contexto.Competencias
                .Where(c => dto.Competencias.Contains(c.CompetenciaId))
                .ToListAsync();
            iniciativa.Competencias.AddRange(competencias);
        }

        if (dto.Etiquetas != null)
        {
            contexto.Etiquetas.RemoveRange(iniciativa.Etiquetas);
            iniciativa.Etiquetas.Clear();

            foreach (var etiqueta in dto.Etiquetas.Select(e => e.Trim()).Distinct())
                iniciativa.Etiquetas.Add(new Etiqueta { Nombre = etiqueta });
        }

        await contexto.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<string, string>> ValidarAgregarMiembroAsync(int iniciativaId, AgregarMiembro dto)
    {
        var errores = new Dictionary<string, string>();

        if (dto.MiembroId is null || dto.MiembroId < 1)
        {
            errores["MiembroId"] = "Debe indicar un ID de miembro válido.";
            return errores;
        }

        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
        {
            errores["IniciativaId"] = "La iniciativa especificada no existe.";
            return errores;
        }

        if (iniciativa.Miembros.Any(m => m.UsuarioId == dto.MiembroId.Value))
        {
            errores["MiembroId"] = "El usuario ya es miembro de esta iniciativa.";
            return errores;
        }

        if (iniciativa.Miembros.Count >= iniciativa.CantidadIntegrantes)
        {
            errores["CantidadIntegrantes"] = "La iniciativa ya alcanzó el límite máximo de integrantes.";
            return errores;
        }

        bool usuarioValido = await contexto.Usuarios
            .AnyAsync(u => u.UsuarioId == dto.MiembroId.Value && u.Estado == "Activa");

        if (!usuarioValido)
        {
            errores["MiembroId"] = "El usuario no existe o su cuenta está inactiva.";
        }

        return errores;
    }

    public async Task<bool> AgregarMiembroAsync(int iniciativaId, AgregarMiembro dto)
    {
        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null || dto.MiembroId is null)
            return false;

        var nuevoMiembro = await contexto.Usuarios.FindAsync(dto.MiembroId.Value);
        if (nuevoMiembro == null)
            return false;

        iniciativa.Miembros.Add(nuevoMiembro);
        iniciativa.FechaUltimaModificacion = DateOnly.FromDateTime(DateTime.Now);

        await contexto.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<string, string>> ValidarEliminarMiembroAsync(int iniciativaId, int miembroId)
    {
        var errores = new Dictionary<string, string>();

        if (miembroId < 1)
        {
            errores["MiembroId"] = "Debe indicar un ID de miembro válido.";
            return errores;
        }

        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
        {
            errores["IniciativaId"] = "La iniciativa especificada no existe.";
            return errores;
        }

        if (iniciativa.PropietarioId == miembroId)
        {
            errores["MiembroId"] = "No se puede eliminar al propietario de la iniciativa.";
            return errores;
        }

        if (!iniciativa.Miembros.Any(m => m.UsuarioId == miembroId))
        {
            errores["MiembroId"] = "El usuario no forma parte de los miembros de esta iniciativa.";
        }

        return errores;
    }

    public async Task<bool> EliminarMiembroAsync(int iniciativaId, int miembroId)
    {
        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
            return false;

        var miembro = iniciativa.Miembros.FirstOrDefault(m => m.UsuarioId == miembroId);
        if (miembro == null)
            return false;

        iniciativa.Miembros.Remove(miembro);
        Solicitud? solicitudAceptada = await contexto.Solicitudes
            .Where(s =>
                s.IniciativaId == iniciativaId &&
                s.UsuarioId == miembroId &&
                s.Estado == ConstantesSolicitud.Aceptada)
            .OrderByDescending(s => s.FechaSolicitud)
            .ThenByDescending(s => s.SolicitudId)
            .FirstOrDefaultAsync();

        if (solicitudAceptada != null)
            solicitudAceptada.Estado = ConstantesSolicitud.Pendiente;

        iniciativa.FechaUltimaModificacion = DateOnly.FromDateTime(DateTime.Now);

        await contexto.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<string, string>> ValidarEliminarIniciativaAsync(int iniciativaId)
    {
        var errores = new Dictionary<string, string>();

        var iniciativa = await contexto.Iniciativas
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
        {
            errores["IniciativaId"] = "La iniciativa especificada no existe.";
            return errores;
        }

        bool tieneProyectos = await contexto.Proyectos
            .AnyAsync(p => p.IniciativaId == iniciativaId);

        if (tieneProyectos)
        {
            errores["Proyecto"] = "No se puede eliminar la iniciativa porque ya tiene un proyecto asociado. Considere archivarla.";
        }

        return errores;
    }

    public async Task<bool> EliminarIniciativaAsync(int iniciativaId)
    {
        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Etiquetas)
            .Include(i => i.Solicitudes)
            .Include(i => i.Competencias)
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == iniciativaId);

        if (iniciativa == null)
            return false;

        // 1. Limpiar tablas intermedias (IniciativaCompetencia e IniciativaMiembro)
        iniciativa.Competencias.Clear();
        iniciativa.Miembros.Clear();

        // 2. Eliminar registros hijos directos (Etiqueta y Solicitud)
        contexto.Etiquetas.RemoveRange(iniciativa.Etiquetas);
        contexto.Solicitudes.RemoveRange(iniciativa.Solicitudes);

        // 3. Eliminar la iniciativa
        contexto.Iniciativas.Remove(iniciativa);

        await contexto.SaveChangesAsync();
        return true;
    }
}

