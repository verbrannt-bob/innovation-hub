using System.Text.Json.Serialization;

namespace servidor_net.Dtos;

//Salida
public record IniciativaDto (
        [property: JsonPropertyName("_id")] string IniciativaId,
        String Titulo,
        String Resumen,
        String Descropcion,
        String Problema, 
        String Beneficios,
        String Categoria, 
        int CantidadIntegrantes,
        String Visibilidad, 
        String Estado,
        int PropietarioId,
        DateOnly FechaCrecion,
        DateOnly FechaUltimaModificacion,
        List<Competencia> Competencias,
        List<Usuario> Miembros,
        List<Etiqueta> Etiquetas,
        List<Solicitud> Solicitudes);


//Entrada
public record CrearIniciativaDto(string? Titulo, string? Resumen, string? Descripcion, string? Problema, string? Beneficiados, string? Categoria, int? CantidadIntegrantes, string? Visibilidad, string? Estado, int? PropietarioId);

//PATCH /api/iniciativas/:id/nuevoMiembro
public record AgregarMiembro(int? MiembroId);

