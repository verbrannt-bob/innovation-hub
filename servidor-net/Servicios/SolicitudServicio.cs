using Microsoft.EntityFrameworkCore;
using servidor_net.Constantes;
using servidor_net.Datos;
using servidor_net.Dtos;
using servidor_net.Modelos;

namespace servidor_net.Servicios;

public class SolicitudServicio
{
    private readonly InnovationHubContext contexto;

    public SolicitudServicio(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    public async Task<List<SolicitudDto>> ListarSolicitudesAsync(int? iniciativaId = null, int? usuarioId = null)
    {
        var query = contexto.Solicitudes.AsQueryable();

        if (iniciativaId.HasValue)
            query = query.Where(s => s.IniciativaId == iniciativaId.Value);

        if (usuarioId.HasValue)
            query = query.Where(s => s.UsuarioId == usuarioId.Value);

        return await query
            .OrderByDescending(s => s.FechaSolicitud)
            .ThenByDescending(s => s.SolicitudId)
            .Select(s => new SolicitudDto(
                s.SolicitudId.ToString(),
                s.UsuarioId.ToString(),
                contexto.Usuarios
                    .Where(u => u.UsuarioId == s.UsuarioId)
                    .Select(u => u.Nombre + " " + u.Apellido1)
                    .FirstOrDefault() ?? string.Empty,
                s.IniciativaId.ToString(),
                contexto.Iniciativas
                    .Where(i => i.IniciativaId == s.IniciativaId)
                    .Select(i => i.Titulo)
                    .FirstOrDefault() ?? string.Empty,
                s.CompetenciaId,
                contexto.Competencias
                    .Where(c => c.CompetenciaId == s.CompetenciaId)
                    .Select(c => c.Nombre)
                    .FirstOrDefault() ?? string.Empty,
                s.DisponibilidadId,
                s.DetalleDisponibilidad,
                s.Mensaje,
                s.Rol,
                s.FechaSolicitud,
                s.Estado
            ))
            .ToListAsync();
    }

    public async Task<SolicitudDto?> ObtenerSolicitudAsync(int id)
    {
        return await contexto.Solicitudes
            .Where(s => s.SolicitudId == id)
            .Select(s => new SolicitudDto(
                s.SolicitudId.ToString(),
                s.UsuarioId.ToString(),
                contexto.Usuarios
                    .Where(u => u.UsuarioId == s.UsuarioId)
                    .Select(u => u.Nombre + " " + u.Apellido1)
                    .FirstOrDefault() ?? string.Empty,
                s.IniciativaId.ToString(),
                contexto.Iniciativas
                    .Where(i => i.IniciativaId == s.IniciativaId)
                    .Select(i => i.Titulo)
                    .FirstOrDefault() ?? string.Empty,
                s.CompetenciaId,
                contexto.Competencias
                    .Where(c => c.CompetenciaId == s.CompetenciaId)
                    .Select(c => c.Nombre)
                    .FirstOrDefault() ?? string.Empty,
                s.DisponibilidadId,
                s.DetalleDisponibilidad,
                s.Mensaje,
                s.Rol,
                s.FechaSolicitud,
                s.Estado
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<Dictionary<string, string>> ValidarCrearSolicitudAsync(CrearSolicitudDto dto)
    {
        var errores = new Dictionary<string, string>();

        // 1. Validación de longitudes y campos NOT NULL según SQL
        if (string.IsNullOrWhiteSpace(dto.Mensaje))
            errores["Mensaje"] = "El mensaje de solicitud es obligatorio.";
        else if (dto.Mensaje.Trim().Length > 100)
            errores["Mensaje"] = "El mensaje no puede exceder los 100 caracteres.";

        if (string.IsNullOrWhiteSpace(dto.Rol))
            errores["Rol"] = "El rol solicitado es obligatorio.";
        else if (dto.Rol.Trim().Length > 50)
            errores["Rol"] = "El rol no puede exceder los 50 caracteres.";

        if (!string.IsNullOrWhiteSpace(dto.DetalleDisponibilidad) && dto.DetalleDisponibilidad.Trim().Length > 100)
            errores["DetalleDisponibilidad"] = "El detalle de disponibilidad no puede exceder los 100 caracteres.";

        // 2. Validación de FKs
        if (dto.UsuarioId is null || dto.UsuarioId < 1)
            errores["UsuarioId"] = "Debe indicar un usuario válido.";
        else if (!await contexto.Usuarios.AnyAsync(u => u.UsuarioId == dto.UsuarioId.Value && u.Estado == "Activa"))
            errores["UsuarioId"] = "El usuario no existe o su cuenta está inactiva.";

        if (dto.CompetenciaId is null || dto.CompetenciaId < 1)
            errores["CompetenciaId"] = "Debe indicar una competencia válida.";
        else if (!await contexto.Competencias.AnyAsync(c => c.CompetenciaId == dto.CompetenciaId.Value))
            errores["CompetenciaId"] = "La competencia seleccionada no existe.";

        if (dto.DisponibilidadId is null || dto.DisponibilidadId < 1)
            errores["DisponibilidadId"] = "Debe indicar una disponibilidad válida.";
        else if (!await contexto.Disponibilidades.AnyAsync(d => d.DisponibilidadId == dto.DisponibilidadId.Value))
            errores["DisponibilidadId"] = "La disponibilidad seleccionada no existe.";

        if (dto.IniciativaId is null || dto.IniciativaId < 1)
        {
            errores["IniciativaId"] = "Debe indicar una iniciativa válida.";
            return errores;
        }

        // 3. Reglas de negocio sobre la iniciativa
        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == dto.IniciativaId.Value);

        if (iniciativa == null)
        {
            errores["IniciativaId"] = "La iniciativa especificada no existe.";
            return errores;
        }

        if (iniciativa.Estado != "En formación de equipo" && iniciativa.Estado != "Activa")
        {
            errores["IniciativaId"] = "No se pueden enviar solicitudes a una iniciativa inactiva.";
        }

        if (iniciativa.Miembros.Count >= iniciativa.CantidadIntegrantes)
        {
            errores["CantidadIntegrantes"] = "La iniciativa ya alcanzó el límite máximo de integrantes.";
        }

        if (dto.UsuarioId.HasValue)
        {
            if (iniciativa.PropietarioId == dto.UsuarioId.Value ||
                iniciativa.Miembros.Any(m => m.UsuarioId == dto.UsuarioId.Value))
            {
                errores["UsuarioId"] = "El usuario ya es miembro de esta iniciativa.";
            }

            bool tienePendiente = await contexto.Solicitudes.AnyAsync(s =>
                s.UsuarioId == dto.UsuarioId.Value &&
                s.IniciativaId == dto.IniciativaId.Value &&
                s.Estado == ConstantesSolicitud.Pendiente);

            if (tienePendiente)
            {
                errores["Solicitud"] = "El usuario ya tiene una solicitud pendiente para esta iniciativa.";
            }
        }

        return errores;
    }

    public async Task<int> CrearSolicitudAsync(CrearSolicitudDto dto)
    {
        var solicitud = new Solicitud
        {
            UsuarioId = dto.UsuarioId!.Value,
            IniciativaId = dto.IniciativaId!.Value,
            CompetenciaId = dto.CompetenciaId!.Value,
            DisponibilidadId = dto.DisponibilidadId!.Value,
            DetalleDisponibilidad = dto.DetalleDisponibilidad?.Trim(),
            Mensaje = dto.Mensaje!.Trim(),
            Rol = dto.Rol!.Trim(),
            FechaSolicitud = DateOnly.FromDateTime(DateTime.UtcNow),
            Estado = ConstantesSolicitud.Pendiente
        };

        contexto.Solicitudes.Add(solicitud);
        await contexto.SaveChangesAsync();

        return solicitud.SolicitudId;
    }

    public async Task<Dictionary<string, string>> ValidarCambioEstadoAsync(int solicitudId, string nuevoEstado)
    {
        var errores = new Dictionary<string, string>();

        var solicitud = await contexto.Solicitudes
            .FirstOrDefaultAsync(s => s.SolicitudId == solicitudId);

        if (solicitud == null)
        {
            errores["SolicitudId"] = "La solicitud especificada no existe.";
            return errores;
        }

        if (solicitud.Estado != ConstantesSolicitud.Pendiente)
        {
            errores["Estado"] = $"Solo se pueden modificar solicitudes pendientes. Estado actual: {solicitud.Estado}.";
            return errores;
        }

        if (nuevoEstado == ConstantesSolicitud.Aceptada)
        {
            var iniciativa = await contexto.Iniciativas
                .Include(i => i.Miembros)
                .FirstOrDefaultAsync(i => i.IniciativaId == solicitud.IniciativaId);

            if (iniciativa == null)
            {
                errores["IniciativaId"] = "La iniciativa asociada ya no existe.";
                return errores;
            }

            if (iniciativa.Miembros.Any(m => m.UsuarioId == solicitud.UsuarioId))
            {
                errores["UsuarioId"] = "El usuario ya es miembro de esta iniciativa.";
                return errores;
            }

            if (iniciativa.Miembros.Count >= iniciativa.CantidadIntegrantes)
            {
                errores["CantidadIntegrantes"] = "La iniciativa ya alcanzó el límite máximo de integrantes.";
            }
        }

        return errores;
    }

    public async Task<bool> AceptarSolicitudAsync(int solicitudId)
    {
        var solicitud = await contexto.Solicitudes
            .FirstOrDefaultAsync(s => s.SolicitudId == solicitudId);

        if (solicitud == null || solicitud.Estado != ConstantesSolicitud.Pendiente)
            return false;

        var iniciativa = await contexto.Iniciativas
            .Include(i => i.Miembros)
            .FirstOrDefaultAsync(i => i.IniciativaId == solicitud.IniciativaId);

        var usuario = await contexto.Usuarios.FindAsync(solicitud.UsuarioId);

        if (iniciativa == null || usuario == null)
            return false;

        solicitud.Estado = ConstantesSolicitud.Aceptada;

        if (!iniciativa.Miembros.Any(m => m.UsuarioId == usuario.UsuarioId))
        {
            iniciativa.Miembros.Add(usuario);
            iniciativa.FechaUltimaModificacion = DateOnly.FromDateTime(DateTime.UtcNow);
        }

        await contexto.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RechazarSolicitudAsync(int solicitudId)
    {
        var solicitud = await contexto.Solicitudes
            .FirstOrDefaultAsync(s => s.SolicitudId == solicitudId);

        if (solicitud == null || solicitud.Estado != ConstantesSolicitud.Pendiente)
            return false;

        solicitud.Estado = ConstantesSolicitud.Rechazada;
        await contexto.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelarSolicitudAsync(int solicitudId)
    {
        var solicitud = await contexto.Solicitudes
            .FirstOrDefaultAsync(s => s.SolicitudId == solicitudId);

        if (solicitud == null || solicitud.Estado != ConstantesSolicitud.Pendiente)
            return false;

        solicitud.Estado = ConstantesSolicitud.Cancelada;
        await contexto.SaveChangesAsync();
        return true;
    }
}