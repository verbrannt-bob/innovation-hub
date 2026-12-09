namespace servidor_net.Constantes;

public static class ConstantesSolicitud
{
    public const string Pendiente = "Pendiente";
    public const string Aceptada = "Aceptada";
    public const string Rechazada = "Rechazada";
    public const string Cancelada = "Cancelada";

    public static readonly string[] EstadosValidos =
    {
        Pendiente,
        Aceptada,
        Rechazada,
        Cancelada
    };
}