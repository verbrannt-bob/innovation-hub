using servidor_net.Dtos;
using servidor_net.Datos;
using servidor_net.Modelos;
using servidor_net.Constantes;
using Microsoft.EntityFrameworkCore;

namespace servidor_net.Servicios;

public class UsuarioServicio
{
    private readonly InnovationHubContext contexto;

    public UsuarioServicio(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    public Task<int> ContarUsuariosAsync()
    {
        return contexto.Usuarios.CountAsync();
    }

    public async Task<List<UsuarioDto>> ListarUsuariosAsync()
    {
        return await contexto.Usuarios
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioDto(
                u.UsuarioId.ToString(),
                u.Email,
                u.Nombre,
                u.Apellido1,
                u.Apellido2 ?? string.Empty,
                u.Tipo,
                u.Carrera,
                u.FechaRegistro,
                u.Estado,
                u.DisponibilidadId,
                u.DisponibilidadDetalles ?? string.Empty,
                u.Descripcion,
                contexto.UsuarioCompetencias
                    .Where(uc => uc.UsuarioId == u.UsuarioId)
                    .Select(uc => new CompetenciaUsuarioDto(
                        uc.CompetenciaId,
                        contexto.Competencias
                            .Where(c => c.CompetenciaId == uc.CompetenciaId)
                            .Select(c => c.Nombre)
                            .FirstOrDefault() ?? string.Empty,
                        uc.Nivel
                    ))
                    .ToList(),
                u.Intereses.ToList()
            ))
            .ToListAsync();
    }

    public async Task<UsuarioDto?> ObtenerUsuarioAsync(int id)
    {
        return await contexto.Usuarios
            .Where(u => u.UsuarioId == id)
            .Select(u => new UsuarioDto(
                u.UsuarioId.ToString(),
                u.Email,
                u.Nombre,
                u.Apellido1,
                u.Apellido2 ?? string.Empty,
                u.Tipo,
                u.Carrera,
                u.FechaRegistro,
                u.Estado,
                u.DisponibilidadId,
                u.DisponibilidadDetalles ?? string.Empty,
                u.Descripcion,
                contexto.UsuarioCompetencias
                    .Where(uc => uc.UsuarioId == u.UsuarioId)
                    .Select(uc => new CompetenciaUsuarioDto(
                        uc.CompetenciaId,
                        contexto.Competencias
                            .Where(c => c.CompetenciaId == uc.CompetenciaId)
                            .Select(c => c.Nombre)
                            .FirstOrDefault() ?? string.Empty,
                        uc.Nivel
                    ))
                    .ToList(),
                u.Intereses.ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExisteUsuarioAsync(int id)
    {
        return await contexto.Usuarios.AnyAsync(u => u.UsuarioId == id);
    }

    public async Task<Dictionary<string, string>> ValidarAgregarCompetenciaAsync(int usuarioId, AgregarCompetenciaUsuarioDto dto)
    {
        var errores = new Dictionary<string, string>();

        if (usuarioId < 1)
        {
            errores["UsuarioId"] = "El ID de usuario no es válido.";
            return errores;
        }

        if (dto.CompetenciaId is null || dto.CompetenciaId < 1)
        {
            errores["CompetenciaId"] = "Debe seleccionar una competencia válida.";
            return errores;
        }

        if (string.IsNullOrWhiteSpace(dto.Nivel) || !ConstantesUsuarios.NivelesCompetenciaValidos.Contains(dto.Nivel))
        {
            errores["Nivel"] = $"Nivel inválido. Valores permitidos: {string.Join(", ", ConstantesUsuarios.NivelesCompetenciaValidos)}.";
        }

        if (!await contexto.Usuarios.AnyAsync(u => u.UsuarioId == usuarioId && u.Estado == "Activa"))
        {
            errores["UsuarioId"] = "El usuario no existe o su cuenta está inactiva.";
            return errores;
        }

        if (!await contexto.Competencias.AnyAsync(c => c.CompetenciaId == dto.CompetenciaId.Value))
        {
            errores["CompetenciaId"] = "La competencia seleccionada no existe.";
            return errores;
        }

        bool yaTieneCompetencia = await contexto.UsuarioCompetencias
            .AnyAsync(uc => uc.UsuarioId == usuarioId && uc.CompetenciaId == dto.CompetenciaId.Value);

        if (yaTieneCompetencia)
        {
            errores["CompetenciaId"] = "El usuario ya tiene registrada esta competencia.";
        }

        return errores;
    }

    public async Task<bool> AgregarCompetenciaAsync(int usuarioId, AgregarCompetenciaUsuarioDto dto)
    {
        if (dto.CompetenciaId is null || string.IsNullOrWhiteSpace(dto.Nivel))
            return false;

        var usuarioCompetencia = new UsuarioCompetencia
        {
            UsuarioId = usuarioId,
            CompetenciaId = dto.CompetenciaId.Value,
            Nivel = dto.Nivel.Trim()
        };

        contexto.UsuarioCompetencias.Add(usuarioCompetencia);
        await contexto.SaveChangesAsync();

        return true;
    }
}