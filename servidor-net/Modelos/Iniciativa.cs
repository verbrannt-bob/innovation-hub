class Iniciativa
{
    public int IniciativaId { get; set; }
    public String Titulo { get; set; } = "";
    public String Resumen { get; set; } = "";
    public String Descripcion { get; set; } = "";
    public String Problema { get; set; } = "";
    public String Beneficiados { get; set; } = "";
    public String Categoria { get; set; } = "";
    public int CantidadIntegrantes { get; set; }
    public String Visibilidad { get; set; } = "";
    public String Estado { get; set; } = "";
    public int PropietarioId { get; set; } //FK Usuario
    public DateOnly FechaCreacion { get; set; }
    public DateOnly FechaUltimaModificacion { get; set; }

    List<Competencia> Competencias { get; set; } = new List<Competencia>();
    List<Usuario> Miembros { get; set; } = new List<Usuario>();
    List<Etiqueta> Etiquetas { get; set; } = new List<Etiqueta>();
    List<Solicitud> Solicitudes { get; set; } = new List<Solicitud>();
    
}