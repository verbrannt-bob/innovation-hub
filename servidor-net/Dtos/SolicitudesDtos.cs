using System.Text.Json.Serialization;

namespace servidor_net.Dtos;

public record SolicitudDto(
    [property: JsonPropertyName("_id")] string SolicitudId,
    string UsuarioId,
    string UsuarioNombre,
    string IniciativaId,
    string IniciativaTitulo,
    int CompetenciaId,
    string CompetenciaNombre,
    int DisponibilidadId,
    string? DetalleDisponibilidad,
    string Mensaje,
    string Rol,
    DateOnly FechaSolicitud,
    string Estado
);

public record CrearSolicitudDto(
    int? UsuarioId,
    int? IniciativaId,
    int? CompetenciaId,
    int? DisponibilidadId,
    string? DetalleDisponibilidad,
    string? Mensaje,
    string? Rol
);