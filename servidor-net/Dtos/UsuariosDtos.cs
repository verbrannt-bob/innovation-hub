using System.Text.Json.Serialization;
using servidor_net.Modelos;
namespace servidor_net.Dtos;

//Salida
public record CompetenciaUsuarioDto(
    int CompetenciaId,
    string Nombre,
    string Nivel
);

public record UsuarioDto(
    [property: JsonPropertyName("_id")] string UsuarioId,
    string Email,
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Tipo,
    string Carrera,
    DateOnly FechaRegistro,
    string Estado,
    int DisponibilidadId,
    string DisponibilidadDetalles,
    string Descripcion,
    List<CompetenciaUsuarioDto> Competencias,
    List<Interes> Intereses
);

public record TotalUsuariosDto(int TotalUsuarios);

public record CrearUsuarioDto(
    String Email,
    String? Nombre,
    String? Apellido1,
    String? Apellido2,
    String? Password,
    String? ConfirmarPassword,
    String? Tipo,
    String? Carrera,
    DateOnly? FechaRegistro,
    String? Estado,
    int? DisponibilidadId,
    String? DisponibilidadDetalles,
    String? Descripcion,
    bool? AceptaTerminos,
    List<Interes>? Intereses
);

public record LoginDto(
    string Email,
    string Password
);

public record TokenDto(
    string Token,
    string Email,
    [property: JsonPropertyName("_id")] string UsuarioId,
    string Nombre,
    string Apellido1
);

public record AgregarCompetenciaUsuarioDto(
    int? CompetenciaId,
    string? Nivel
);