using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MaratonApi.Errores;
using servidor_net.Constantes;
using servidor_net.Dtos;
using servidor_net.Servicios;

namespace servidor_net.Controllers;

[ApiController]
[Authorize]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly SolicitudServicio servicio;

    public SolicitudesController(SolicitudServicio servicio)
    {
        this.servicio = servicio;
    }

    // GET api/solicitudes?iniciativaId=1&usuarioId=2
    [HttpGet]
    public async Task<ActionResult<List<SolicitudDto>>> Listar([FromQuery] int? iniciativaId, [FromQuery] int? usuarioId)
    {
        return Ok(await servicio.ListarSolicitudesAsync(iniciativaId, usuarioId));
    }

    // GET api/solicitudes/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SolicitudDto>> Obtener(string id)
    {
        if (!int.TryParse(id, out int solicitudId) || solicitudId < 1)
            return BadRequest(Errores.IdInvalido());

        SolicitudDto? solicitud = await servicio.ObtenerSolicitudAsync(solicitudId);
        if (solicitud == null)
            return NotFound(new { mensaje = "La solicitud especificada no existe." });

        return Ok(solicitud);
    }

    // POST api/solicitudes
    [HttpPost]
    public async Task<ActionResult<SolicitudDto>> Crear([FromBody] CrearSolicitudDto dto)
    {
        var claimUsuarioId = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claimUsuarioId?.Value, out int usuarioId) || usuarioId < 1)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        var errores = await servicio.ValidarCrearSolicitudAsync(dto, usuarioId);
        if (errores.Count > 0)
            return BadRequest(errores);

        int nuevaId = await servicio.CrearSolicitudAsync(dto, usuarioId);
        SolicitudDto? creada = await servicio.ObtenerSolicitudAsync(nuevaId);

        return CreatedAtAction(nameof(Obtener), new { id = nuevaId }, creada);
    }

    // PATCH api/solicitudes/{id}/aprobar
    [HttpPatch("{id}/aprobar")]
    public async Task<IActionResult> Aprobar(string id)
    {
        if (!int.TryParse(id, out int solicitudId) || solicitudId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarCambioEstadoAsync(solicitudId, ConstantesSolicitud.Aceptada);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("SolicitudId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.AceptarSolicitudAsync(solicitudId);
        return NoContent();
    }

    // PATCH api/solicitudes/{id}/rechazar
    [HttpPatch("{id}/rechazar")]
    public async Task<IActionResult> Rechazar(string id)
    {
        if (!int.TryParse(id, out int solicitudId) || solicitudId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarCambioEstadoAsync(solicitudId, ConstantesSolicitud.Rechazada);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("SolicitudId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.RechazarSolicitudAsync(solicitudId);
        return NoContent();
    }

    // PATCH api/solicitudes/{id}/cancelar
    [HttpPatch("{id}/cancelar")]
    public async Task<IActionResult> Cancelar(string id)
    {
        if (!int.TryParse(id, out int solicitudId) || solicitudId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await servicio.ValidarCambioEstadoAsync(solicitudId, ConstantesSolicitud.Cancelada);
        if (errores.Count > 0)
        {
            if (errores.ContainsKey("SolicitudId"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await servicio.CancelarSolicitudAsync(solicitudId);
        return NoContent();
    }
}