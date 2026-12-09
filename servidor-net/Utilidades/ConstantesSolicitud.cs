namespace servidor_net.Constantes;

public static class ConstantesSolicitudes
{
    public static readonly HashSet<string> EstadosValidos = new(StringComparer.Ordinal)
    {
        "Pendiente",
        "Aceptada",
        "Rechazada",
        "Cancelada"
    };
}