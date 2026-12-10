using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MaratonApi.Errores;
using servidor_net.Dtos;
using servidor_net.Servicios;

namespace servidor_net.Controllers;

[ApiController]
[Route("api/iniciativas")]
public class IniciativasController : ControllerBase
{
    private readonly IniciativaServicio servicio;

    public IniciativasController(IniciativaServicio servicio)
    {
        this.servicio = servicio;
    }

    // GET api/iniciativas
    [HttpGet]
    public async Task<ActionResult<List<IniciativaDto>>> Listar()
    {
        return Ok(await servicio.ListarIniciativasAsync());
    }

    // GET api/iniciativas/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<IniciativaDto>> Obtener(string id)
    {
        if (!int.TryParse(id, out int iniciativaId) || iniciativaId < 1)
            return BadRequest(Errores.IdInvalido());

        IniciativaDto? iniciativa = await servicio.ObtenerIniciativaAsync(iniciativaId);
        if (iniciativa == null)
            return NotFound(Errores.SerieNoEncontrada());

        return Ok(iniciativa);
    }

    // POST api/iniciativas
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

    // PUT api/iniciativas/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(string id, [FromBody] ActualizarIniciativaDto dto)
    {
        if (!int.TryParse(id, out int iniciativaId) || iniciativaId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarActualizarIniciativaAsync(iniciativaId, dto);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("IniciativaId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        if (!await servicio.ActualizarIniciativaAsync(iniciativaId, dto))
            return NotFound(new { mensaje = "La iniciativa especificada no existe." });

        return NoContent();
    }

    // PATCH api/iniciativas/{id}/nuevoMiembro
    [HttpPatch("{id}/nuevoMiembro")]
    public async Task<IActionResult> AgregarMiembro(string id, [FromBody] AgregarMiembro dto)
    {
        if (!int.TryParse(id, out int iniciativaId) || iniciativaId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarAgregarMiembroAsync(iniciativaId, dto);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("IniciativaId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.AgregarMiembroAsync(iniciativaId, dto);
        return NoContent();
    }

    // DELETE api/iniciativas/{id}/miembros/{miembroId}
    [HttpDelete("{id}/miembro/{miembroId}")]
    public async Task<IActionResult> EliminarMiembro(string id, string miembroId)
    {
        if (!int.TryParse(id, out int iniciativaId) || iniciativaId < 1 ||
            !int.TryParse(miembroId, out int usuarioId) || usuarioId < 1)
        {
            return BadRequest(Errores.IdInvalido());
        }

        var errores = await servicio.ValidarEliminarMiembroAsync(iniciativaId, usuarioId);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("IniciativaId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.EliminarMiembroAsync(iniciativaId, usuarioId);
        return NoContent();
    }

    // DELETE api/iniciativas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(string id)
    {
        if (!int.TryParse(id, out int iniciativaId) || iniciativaId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarEliminarIniciativaAsync(iniciativaId);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("IniciativaId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.EliminarIniciativaAsync(iniciativaId);
        return NoContent();
    }
}