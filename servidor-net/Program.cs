using InnovationHubContext contexto = Conexion.CrearContext();

bool conecta = contexto.Database.CanConnect();
Console.WriteLine($"¿Conecta con la base? {conecta}");
