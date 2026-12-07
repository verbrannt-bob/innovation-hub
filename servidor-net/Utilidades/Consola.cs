// Utilidades/Consola.cs · Métodos de ayuda para leer datos del teclado
static class Consola
{
    // Pide un texto obligatorio: vuelve a preguntar si se deja vacío
    public static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto != null && texto.Trim() != "")
            {
                return texto.Trim();
            }
            Console.WriteLine("   Este dato es obligatorio.");
        }
    }
 
    // Pide un texto opcional: devuelve null si se deja vacío
    public static string? LeerOpcional(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();
        if (texto == null || texto.Trim() == "")
        {
            return null;
        }
        return texto.Trim();
    }
 
    // Pide un número entero: vuelve a preguntar si no es un número
    public static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (int.TryParse(texto, out int numero))
            {
                return numero;
            }
            Console.WriteLine("   Escriba un número entero.");
        }
    }
}
