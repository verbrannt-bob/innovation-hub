namespace servidor_net.Modelos;
public class Solicitud
{
    public int SolicitudId { get; set; }
    public int UsuarioId { get; set; } //FK Usuario
    public int IniciativaId { get; set; } //FK Iniciativa
    public int CompetenciaId { get; set; } //FK Comptencia
    public int DisponibilidadId { get; set; } //FK Disponibilidad
    public String? DetalleDisponibilidad { get; set; }
    public String Mensaje { get; set; } = "";
    public String Rol { get; set; } = "";
    public DateOnly FechaSolicitud { get; set; }
    public String Estado { get; set; } = "";
    
}