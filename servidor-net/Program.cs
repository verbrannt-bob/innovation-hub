using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using servidor_net.Datos;
using servidor_net.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MaratonApi.Errores;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddUserSecrets<Program>();

// 1. Controladores
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            Dictionary<string, string> detalles = new Dictionary<string, string>();
            foreach (KeyValuePair<string, ModelStateEntry> entrada in contexto.ModelState)
            {
                if (!entrada.Key.StartsWith("$"))
                {
                    continue;
                }
                foreach (ModelError error in entrada.Value.Errors)
                {
                    // Si no es un problema de tipo, el texto no es un JSON válido
                    if (!error.ErrorMessage.StartsWith("The JSON value could not be converted"))
                    {
                        return new BadRequestObjectResult(
                            Errores.Crear("JSON_INVALIDO", "El cuerpo no es un JSON válido."));
                    }
                }
                detalles[entrada.Key.Substring(2)] = "El valor no tiene el formato correcto.";
            }
            return new BadRequestObjectResult(Errores.DatosInvalidos(detalles));
        };
    });

// 2. Base de datos (SQL Server)
builder.Services.AddDbContext<InnovationHubContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("innovation-hub")));

// 3. Servicios de la aplicación (Inyección de Dependencias)
builder.Services.AddScoped<AuthServicio>();
builder.Services.AddScoped<UsuarioServicio>();
builder.Services.AddScoped<IniciativaServicio>();
builder.Services.AddScoped<SolicitudServicio>();

// 4. Autenticación con JWT Bearer
string jwtPassword = builder.Configuration["Jwt:Password"]
    ?? throw new InvalidOperationException("Falta configurar 'Jwt:Password' en user-secrets.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtPassword))
        };
    });

builder.Services.AddAuthorization();

// 5. CORS (permite peticiones desde tu frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("Cliente", politica =>
    {
        politica.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

WebApplication app = builder.Build();

// 6. Pipeline de Middlewares
app.UseExceptionHandler(manejador => manejador.Run(async contexto =>
{
    contexto.Response.StatusCode = 500;
    await contexto.Response.WriteAsJsonAsync(
        Errores.Crear("ERROR_INTERNO", "Ocurrió un error inesperado."));
}));

app.UseHttpsRedirection();

app.UseCors("Cliente");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallback(async contexto =>
{
    contexto.Response.StatusCode = 404;
    await contexto.Response.WriteAsJsonAsync(Errores.Crear("RUTA_NO_ENCONTRADA",
        $"No existe {contexto.Request.Method} {contexto.Request.Path}"));
});

app.Run();