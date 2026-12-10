using System.Text.Json.Serialization;
using servidor_net.Modelos;

namespace servidor_net.Dtos;

//Salida
public record IniciativaDto(
        [property: JsonPropertyName("_id")] string IniciativaId,
        String Titulo,
        String Tipo,
        String Resumen,
        String Descripcion,
        String Problema,
        String Beneficiados,
        String Categoria,
        int CantidadIntegrantes,
        String Visibilidad,
        String Estado,
        String PropietarioId,
        String PropietarioNombre,
        DateOnly FechaCreacion,
        DateOnly FechaUltimaModificacion,
        List<Competencia> Competencias,
        List<Usuario> Miembros,
        List<Etiqueta> Etiquetas,
        List<Solicitud> Solicitudes);


//Entrada
public record CrearIniciativaDto(
    string? Titulo,
    string? Tipo,
    string? Resumen,
    string? Descripcion,
    string? Problema,
    string? Beneficiados,
    string? Categoria,
    int? CantidadIntegrantes,
    string? Visibilidad,
    string? Estado,
    string? PropietarioId,
    List<int>? Competencias,
    List<string>? Etiquetas,
    List<string>? Miembros
);

public record ActualizarIniciativaDto(
    string? Titulo,
    string? Tipo,
    string? Resumen,
    string? Descripcion,
    string? Problema,
    string? Beneficiados,
    string? Categoria,
    int? CantidadIntegrantes,
    string? Visibilidad,
    string? Estado,
    List<int>? Competencias,
    List<string>? Etiquetas
);

//PATCH /api/iniciativas/:id/nuevoMiembro
public record AgregarMiembro(int? MiembroId);

