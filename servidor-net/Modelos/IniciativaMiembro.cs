namespace servidor_net.Modelos;
public class IniciativaMiembro
{
    public int IniciativaId { get; set; } //FK Iniciativa
    public int MiembroId { get; set; } // FK Usuario
    
}