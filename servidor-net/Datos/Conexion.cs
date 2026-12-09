using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
namespace servidor_net.Datos;
 
public static class Conexion
{
    public static InnovationHubContext CrearContext()
    {
        // 1. Leer la configuración del proyecto (User Secrets)
        IConfiguration configuracion = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

        // 2. Tomar la cadena llamada "DBInnovationHub"
        string? cadena = configuracion.GetConnectionString("innovation-hub");
        if (cadena == null)
        {
            throw new InvalidOperationException(
                "No se encontró la cadena 'ConnectionStrings:DBInnovationHub' en User Secrets.");
        }

        // 3. Preparar las opciones: SQL Server con esa cadena
        DbContextOptions<InnovationHubContext> opciones =
            new DbContextOptionsBuilder<InnovationHubContext>()
                .UseSqlServer(cadena)
                .Options;

        return new InnovationHubContext(opciones);
    }
}