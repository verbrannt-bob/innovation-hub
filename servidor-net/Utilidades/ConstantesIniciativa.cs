namespace servidor_net.Utilidades;

public static class ConstantesIniciativa
{
    public static readonly HashSet<string> TiposValidos = new(StringComparer.Ordinal)
    {
        "Idea",
        "Reto",
        "Necesidad"
    };

    public static readonly HashSet<string> CategoriasValidas = new(StringComparer.Ordinal)
    {
        "Tecnología",
        "Educación",
        "Sostenibilidad",
        "Impacto Social",
        "Negocios y emprendimiento",
        "Salud y bienestar",
        "Cultura y creatividad",
        "Otro"
    };

    public static readonly HashSet<string> VisibilidadesValidas = new(StringComparer.Ordinal)
    {
        "Pública",
        "Institucional",
        "Restringida",
        "Privada"
    };

    public static readonly HashSet<string> EstadosValidos = new(StringComparer.Ordinal)
    {
        "Borrador",
        "Publicada",
        "En formación de equipo",
        "Convertida de proyecto",
        "Archivada"
    };
}