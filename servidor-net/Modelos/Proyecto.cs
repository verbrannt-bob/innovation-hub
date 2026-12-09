namespace servidor_net.Modelos;
public class Proyecto
{
    public int ProyectoId { get; set; }
    public String Titulo { get; set; } = "";
    public String Objetivo { get; set; } = "";
    public String Descripcion { get; set; } = "";
    public DateOnly Fechainicio { get; set; }
    public DateOnly? FechaFinal { get; set; }
    public DateOnly FechaCreacion { get; set; }
    public String Estado { get; set; } = "";
    public int IniciativaId { get; set; } //FK Inicitiva
    public int PropietarioId { get; set; } //FK Usuario
    public List<Tecnologia> Tecnologias { get; set; } = new List<Tecnologia>();
}