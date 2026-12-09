using servidor_net.Modelos;
using Microsoft.EntityFrameworkCore;
namespace servidor_net.Datos;

public class InnovationHubContext : DbContext
{
    public InnovationHubContext(DbContextOptions<InnovationHubContext> opciones) : base(opciones)
    {
    }

    public DbSet<Competencia> Competencias => Set<Competencia>();
    public DbSet<Disponibilidad> Disponibilidades => Set<Disponibilidad>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
    public DbSet<Iniciativa> Iniciativas => Set<Iniciativa>();
    public DbSet<IniciativaCompetencia> IniciativaCompetencias => Set<IniciativaCompetencia>();
    public DbSet<IniciativaMiembro> IniciativaMiembros => Set<IniciativaMiembro>();
    public DbSet<Interes> Intereses => Set<Interes>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<ProyectoTecnologia> ProyectoTecnologias => Set<ProyectoTecnologia>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Tecnologia> Tecnologias => Set<Tecnologia>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<UsuarioCompetencia> UsuarioCompetencias => Set<UsuarioCompetencia>();
    public DbSet<UsuarioInteres> UsuarioIntereses => Set<UsuarioInteres>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioCompetencia>()
            .HasKey(uc => new { uc.UsuarioId, uc.CompetenciaId });

        modelBuilder.Entity<UsuarioInteres>()
            .HasKey(ui => new { ui.UsuarioId, ui.InteresId });

        modelBuilder.Entity<IniciativaCompetencia>()
            .HasKey(ic => new { ic.IniciativaId, ic.CompetenciaId });

        modelBuilder.Entity<IniciativaMiembro>()
            .HasKey(im => new { im.IniciativaId, im.MiembroId });

        modelBuilder.Entity<ProyectoTecnologia>()
            .HasKey(pt => new { pt.ProyectoId, pt.TecnologiaId });
    }
}