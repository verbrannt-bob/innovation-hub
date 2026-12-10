using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using servidor_net.Datos;
using servidor_net.Dtos;
using servidor_net.Modelos;
using servidor_net.Constantes;
public class AuthServicio
{
    private InnovationHubContext contexto;
    private IConfiguration configuracion;
    private PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

    public AuthServicio(InnovationHubContext contexto, IConfiguration configuracion)
    {
        this.contexto = contexto;
        this.configuracion = configuracion;
    }

    public async Task<List<string>> ValidarRegistroAsync(CrearUsuarioDto datos)
    {
        var errores = new List<string>();

        // Nombre (VARCHAR(50) NOT NULL)
        if (string.IsNullOrWhiteSpace(datos.Nombre) || datos.Nombre.Trim().Length < 2)
            errores.Add("Escriba un nombre de al menos 2 caracteres.");
        else if (datos.Nombre.Trim().Length > 50)
            errores.Add("El nombre no puede exceder los 50 caracteres.");

        // Apellido1 (VARCHAR(50) NOT NULL)
        if (string.IsNullOrWhiteSpace(datos.Apellido1) || datos.Apellido1.Trim().Length < 2)
            errores.Add("Escriba un primer apellido de al menos 2 caracteres.");
        else if (datos.Apellido1.Trim().Length > 50)
            errores.Add("El primer apellido no puede exceder los 50 caracteres.");

        // Apellido2 (VARCHAR(50) NULL)
        if (!string.IsNullOrWhiteSpace(datos.Apellido2) && datos.Apellido2.Trim().Length > 50)
            errores.Add("El segundo apellido no puede exceder los 50 caracteres.");

        // Email (VARCHAR(50) NOT NULL UNIQUE)
        if (!datos.Email.Contains("@"))
        {
            errores.Add("El correo no tiene @");
        }
        else if (datos.Email.Trim().Length > 50)
        {
            errores.Add("El email no puede exceder los 50 caracteres.");
        }
        else
        {
            string emailNormalizado = datos.Email.Trim().ToLower();
            bool emailExiste = await contexto.Usuarios
                .AnyAsync(u => u.Email.ToLower() == emailNormalizado);

            if (emailExiste)
                errores.Add("Este correo electrónico ya está registrado.");
        }

        // Password y confirmación
        if (string.IsNullOrWhiteSpace(datos.Password) || datos.Password.Trim().Length < 4)
            errores.Add("La contraseña debe tener al menos 4 caracteres.");

        if (datos.Password != datos.ConfirmarPassword)
            errores.Add("Las contraseñas no coinciden.");

        // Tipo (CK_UsuarioTipo)
        if (string.IsNullOrWhiteSpace(datos.Tipo) || !ConstantesUsuarios.TiposValidos.Contains(datos.Tipo))
            errores.Add("Elija un tipo de miembro válido.");

        // Carrera (VARCHAR(50) NOT NULL)
        if (string.IsNullOrWhiteSpace(datos.Carrera) || datos.Carrera.Trim().Length < 2)
            errores.Add("Escriba una carrera o área profesional de al menos 2 caracteres.");
        else if (datos.Carrera.Trim().Length > 50)
            errores.Add("La carrera no puede exceder los 50 caracteres.");

        // Acepta términos
        if (datos.AceptaTerminos != true)
            errores.Add("Debe aceptar los términos de utilización.");

        // Validaciones adicionales requeridas por las columnas NOT NULL / FK de la tabla Usuario en SQL
        if (string.IsNullOrWhiteSpace(datos.Descripcion))
            errores.Add("La descripción es obligatoria.");
        else if (datos.Descripcion.Trim().Length > 255)
            errores.Add("La descripción no puede exceder los 255 caracteres.");

        if (datos.DisponibilidadId is null || datos.DisponibilidadId < 1)
        {
            errores.Add("Debe seleccionar una disponibilidad válida.");
        }
        else
        {
            var disponibilidad = await contexto.Disponibilidades
                .FirstOrDefaultAsync(d => d.DisponibilidadId == datos.DisponibilidadId.Value);

            if (disponibilidad == null)
            {
                errores.Add("La disponibilidad seleccionada no existe.");
            }
            else if (disponibilidad.Nombre.Equals("Otro", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(datos.DisponibilidadDetalles))
                    errores.Add("Debe especificar los detalles de disponibilidad cuando selecciona 'Otro'.");
                else if (datos.DisponibilidadDetalles.Trim().Length > 100)
                    errores.Add("Los detalles de disponibilidad no pueden exceder los 100 caracteres.");
            }
        }

        // Validación de Intereses (Interes.Nombre VARCHAR(100) NOT NULL)
        if (datos.Intereses != null && datos.Intereses.Count > 0)
        {
            if (datos.Intereses.Any(i => string.IsNullOrWhiteSpace(i.Nombre)))
                errores.Add("Los nombres de los intereses no pueden estar vacíos.");
            else if (datos.Intereses.Any(i => i.Nombre.Trim().Length > 100))
                errores.Add("Cada interés puede tener un máximo de 100 caracteres.");
        }

        return errores;
    }

    public async Task<Usuario?> RegistrarUsuarioAsync(CrearUsuarioDto datos)
    {

        var disponibilidadSeleccionada = await contexto.Disponibilidades.FirstOrDefaultAsync(d => d.DisponibilidadId == datos.DisponibilidadId);
        bool esOtro = disponibilidadSeleccionada != null && disponibilidadSeleccionada.Nombre.Equals("Otro", StringComparison.OrdinalIgnoreCase);
        
        var usuario = new Usuario
        {
            Email = datos.Email!.Trim().ToLower(),
            Nombre = datos.Nombre!.Trim(),
            Apellido1 = datos.Apellido1!.Trim(),
            Apellido2 = datos.Apellido2?.Trim(),
            Tipo = datos.Tipo!,
            Carrera = datos.Carrera!.Trim(),
            FechaRegistro = DateOnly.FromDateTime(DateTime.UtcNow),
            Estado = "Activa",
            DisponibilidadId = datos.DisponibilidadId!.Value,
            DisponibilidadDetalles = esOtro ? datos.DisponibilidadDetalles!.Trim() : null,
            Descripcion = datos.Descripcion?.Trim() ?? string.Empty
        };

        // Hash de la contraseña (recuerda ampliar ClaveHash a VARCHAR(255) en SQL)
        usuario.ClaveHash = hasher.HashPassword(usuario, datos.Password!);

        // Agregar intereses (reutiliza los existentes por nombre o crea los nuevos)
        if (datos.Intereses != null && datos.Intereses.Count > 0)
        {
            // 1. Limpiar espacios y evitar duplicados en el mismo envío (sin distinguir mayúsculas/minúsculas)
            var nombresUnicos = datos.Intereses
                .Select(i => i.Nombre.Trim())
                .Where(nombre => !string.IsNullOrEmpty(nombre))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var nombresEnMinuscula = nombresUnicos.Select(n => n.ToLower()).ToList();

            // 2. Buscar en la BD cuáles ya existen en una sola consulta
            var interesesExistentes = await contexto.Intereses
                .Where(i => nombresEnMinuscula.Contains(i.Nombre.ToLower()))
                .ToListAsync();

            // Diccionario para buscar rápido en memoria por nombre en minúscula
            var mapaExistentes = interesesExistentes
                .ToDictionary(i => i.Nombre.ToLower(), i => i);

            // 3. Vincular el existente o instanciar uno nuevo
            foreach (var nombreOriginal in nombresUnicos)
            {
                if (mapaExistentes.TryGetValue(nombreOriginal.ToLower(), out var interesExistente))
                {
                    // Ya existía: EF Core solo insertará la relación en UsuarioInteres
                    usuario.Intereses.Add(interesExistente);
                }
                else
                {
                    // No existía: EF Core lo creará en Interes y luego lo vinculará en UsuarioInteres
                    usuario.Intereses.Add(new Interes { Nombre = nombreOriginal });
                }
            }
        }

        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();

        return usuario;
    }

    public async Task<TokenDto?> LoginAsync(LoginDto datos)
    {
        Usuario? usuario = await contexto.Usuarios.FirstOrDefaultAsync(u => u.Email.ToLower() == datos.Email!.Trim().ToLower());
        if (usuario == null)
        {
            return null;
        }
        PasswordVerificationResult resultado;
        try
        {
            resultado = hasher.VerifyHashedPassword(usuario, usuario.ClaveHash, datos.Password!);
        }
        catch (FormatException)
        {
            return null;
        }
        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }
        string token = CrearToken(usuario);
        return new TokenDto(
            token,
            usuario.Email,
            usuario.UsuarioId.ToString(),
            usuario.Nombre,
            usuario.Apellido1
        );
    }


    public string CrearToken(Usuario usuario)
    {
        string password = configuracion["Jwt:Password"]!;
        SymmetricSecurityKey llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(password));

        SecurityTokenDescriptor descripcion = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new List<Claim>
            {
                new Claim("sub", usuario.UsuarioId.ToString()),     // quién es: su Id
                new Claim("name", usuario.Nombre),
                new Claim("email", usuario.Email)
            }),
            Expires = DateTime.UtcNow.AddHours(2),           // vence en 2 horas
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(descripcion);
    }

}