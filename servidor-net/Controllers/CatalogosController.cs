using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using servidor_net.Datos;

namespace servidor_net.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api")]
public class CatalogosController : ControllerBase
{
    private readonly InnovationHubContext contexto;

    public CatalogosController(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    [HttpGet("competencias")]
    public async Task<ActionResult<List<CompetenciaCatalogoDto>>> ObtenerCompetencias()
    {
        var competencias = await contexto.Competencias
            .AsNoTracking()
            .OrderBy(competencia => competencia.Nombre)
            .Select(competencia => new CompetenciaCatalogoDto(
                competencia.CompetenciaId,
                competencia.Nombre))
            .ToListAsync();

        return Ok(competencias);
    }

    [HttpGet("disponibilidades")]
    public async Task<ActionResult<List<DisponibilidadCatalogoDto>>> ObtenerDisponibilidades()
    {
        var disponibilidades = await contexto.Disponibilidades
            .AsNoTracking()
            .OrderBy(disponibilidad => disponibilidad.DisponibilidadId)
            .Select(disponibilidad => new DisponibilidadCatalogoDto(
                disponibilidad.DisponibilidadId,
                disponibilidad.Nombre,
                disponibilidad.Detalles))
            .ToListAsync();

        return Ok(disponibilidades);
    }
}

public record CompetenciaCatalogoDto(int CompetenciaId, string Nombre);

public record DisponibilidadCatalogoDto(int DisponibilidadId, string Nombre, string Detalles);
