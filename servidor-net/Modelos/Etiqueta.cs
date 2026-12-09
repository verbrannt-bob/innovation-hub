namespace servidor_net.Modelos;
public class Etiqueta
{
    public int EtiquetaId { get; set; } 
    public int IniciativaId { get; set; } //FK Iniciativa
    public String Nombre { get; set; } = "";
    
}