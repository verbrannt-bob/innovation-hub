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