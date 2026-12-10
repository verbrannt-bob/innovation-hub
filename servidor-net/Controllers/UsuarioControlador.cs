using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MaratonApi.Errores;
using servidor_net.Dtos;
using servidor_net.Servicios;

namespace servidor_net.Controllers;

[ApiController]
[Authorize]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioServicio usuarioServicio;
    private readonly AuthServicio authServicio;

    public UsuariosController(UsuarioServicio usuarioServicio, AuthServicio authServicio)
    {
        this.usuarioServicio = usuarioServicio;
        this.authServicio = authServicio;
    }

    // GET api/usuarios
    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> Listar()
    {
        return Ok(await usuarioServicio.ListarUsuariosAsync());
    }

    // GET api/usuarios/total
    [HttpGet("total")]
    [AllowAnonymous]
    public async Task<ActionResult<TotalUsuariosDto>> ObtenerTotal()
    {
        return Ok(new TotalUsuariosDto(await usuarioServicio.ContarUsuariosAsync()));
    }

    // GET api/usuarios/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioDto>> Obtener(string id)
    {
        if (!int.TryParse(id, out int usuarioId) || usuarioId < 1)
            return BadRequest(Errores.IdInvalido());

        UsuarioDto? usuario = await usuarioServicio.ObtenerUsuarioAsync(usuarioId);
        if (usuario == null)
            return NotFound(new { mensaje = "El usuario especificado no existe." });

        return Ok(usuario);
    }

    // POST api/usuarios/registro
    [HttpPost()]
    [AllowAnonymous]
    public async Task<IActionResult> Registrar([FromBody] CrearUsuarioDto dto)
    {
        var errores = await authServicio.ValidarRegistroAsync(dto);
        if (errores.Count > 0)
            return BadRequest(errores);

        var usuarioCreado = await authServicio.RegistrarUsuarioAsync(dto);
        if (usuarioCreado == null)
            return BadRequest(new { mensaje = "No se pudo completar el registro del usuario." });

        // Generar token inmediatamente o devolver datos básicos del usuario registrado
        string token = authServicio.CrearToken(usuarioCreado);

        return Created(
            $"/api/usuarios/{usuarioCreado.UsuarioId}",
            new
            {
                id = usuarioCreado.UsuarioId.ToString(),
                email = usuarioCreado.Email,
                nombre = usuarioCreado.Nombre,
                token
            });
    }

    // POST api/usuarios/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { mensaje = "Debe proporcionar correo y contraseña." });

        TokenDto? tokenDto = await authServicio.LoginAsync(dto);
        if (tokenDto == null)
            return Unauthorized(new { mensaje = "Credenciales inválidas." });

        return Ok(tokenDto);
    }

    // POST api/usuarios/{id}/competencias
    [HttpPost("{id}/competencias")]
    public async Task<IActionResult> AgregarCompetencia(string id, [FromBody] AgregarCompetenciaUsuarioDto dto)
    {
        if (!int.TryParse(id, out int usuarioId) || usuarioId < 1)
            return BadRequest(Errores.IdInvalido());

        var errores = await usuarioServicio.ValidarAgregarCompetenciaAsync(usuarioId, dto);
        if (errores.Count > 0)
        {
            if (errores.TryGetValue("UsuarioId", out var errorUsuario) && errorUsuario.Contains("no existe"))
                return NotFound(errores);

            return BadRequest(errores);
        }

        await usuarioServicio.AgregarCompetenciaAsync(usuarioId, dto);
        return NoContent();
    }
}