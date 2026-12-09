namespace servidor_net.Modelos;
public class Usuario
{
    public int UsuarioId { get; set; }
    public String Email { get; set; } = "";
    public String Nombre { get; set; } = "";
    public String Apellido1 { get; set; } = "";
    public String? Apellido2 { get; set; }
    public String ClaveHash { get; set; } = "";
    public String Tipo { get; set; } = "";
    public String Carrera { get; set; } = "";
    public DateOnly FechaRegistro { get; set; }
    public String Estado { get; set; } = "";
    public int DisponibilidadId { get; set; } //FK Disponibilidad
    public String? DisponibilidadDetalles { get; set; }
    public String Descripcion { get; set; } = "";

    public List<Competencia> Competencias { get; set; } = new List<Competencia>();
    public List<Interes> Intereses { get; set; } = new List<Interes>();
    
}