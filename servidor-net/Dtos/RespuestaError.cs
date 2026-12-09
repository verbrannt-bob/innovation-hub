// Dtos/RespuestaError.cs · El formato de error del contrato:
// { "error": { "codigo": "…", "mensaje": "…", "detalles": { "campo": "mensaje" } } }
using System.Text.Json.Serialization;
 
namespace MaratonApi.Errores;
 
public record DetalleError(
    string Codigo,
    string Mensaje,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    Dictionary<string, string>? Detalles);    // si es null, no se escribe (como undefined en Express)
 
public record RespuestaError(DetalleError Error);
 
// Los errores que se repiten, en un solo lugar (el equivalente de new HttpError(…))
public static class Errores
{
    public static RespuestaError Crear(string codigo, string mensaje, Dictionary<string, string>? detalles = null)
    {
        return new RespuestaError(new DetalleError(codigo, mensaje, detalles));
    }
 
    public static RespuestaError DatosInvalidos(Dictionary<string, string> detalles)
    {
        return Crear("DATOS_INVALIDOS", "Revise los datos enviados.", detalles);
    }
 
    public static RespuestaError IdInvalido()
    {
        return Crear("ID_INVALIDO", "El identificador no es válido.");
    }
 
    public static RespuestaError SerieNoEncontrada()
    {
        return Crear("NO_ENCONTRADA", "La serie no existe.");
    }
}
