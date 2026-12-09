using System.Text.Json.Serialization;
using servidor_net.Modelos;
namespace servidor_net.Dtos;

//Salida
public record UsuarioDto(
    [property: JsonPropertyName("_id")] string UsuarioId,
    String Email,
    String Nombre,
    String Apellido1,
    String Apellido2,
    String Tipo,
    String Carrera,
    DateOnly FechaRegistro,
    String Estado,
    int DisponibilidadId,
    String DisponibilidadDetalles,
    String Descripcion,
    List<Competencia> Competencias,
    List<Interes> Intereses
);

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
    string Email
);

public record AgregarCompetenciaUsuarioDto(
    int? CompetenciaId,
    string? Nivel
);