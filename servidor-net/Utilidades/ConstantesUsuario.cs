namespace servidor_net.Constantes;

public static class ConstantesUsuarios
{
    public static readonly HashSet<string> TiposValidos = new(StringComparer.Ordinal)
    {
        "Estudiante",
        "Docente",
        "Administrativo"
    };

    public static readonly HashSet<string> EstadosValidos = new(StringComparer.Ordinal)
    {
        "Activa",
        "Inactiva"
    };

    public static readonly HashSet<string> NivelesCompetenciaValidos = new(StringComparer.Ordinal)
    {
        "Básico",
        "Intermedio",
        "Avanzado"
    };
}