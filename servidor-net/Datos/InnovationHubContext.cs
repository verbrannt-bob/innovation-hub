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
        // 1. Mapeo exacto a nombres de tabla en singular (según crearSQL.sql)
        modelBuilder.Entity<Competencia>().ToTable("Competencia");
        modelBuilder.Entity<Disponibilidad>().ToTable("Disponibilidad");
        modelBuilder.Entity<Etiqueta>().ToTable("Etiqueta");
        modelBuilder.Entity<Iniciativa>().ToTable("Iniciativa");
        modelBuilder.Entity<IniciativaCompetencia>().ToTable("IniciativaCompetencia");
        modelBuilder.Entity<IniciativaMiembro>().ToTable("IniciativaMiembro");
        modelBuilder.Entity<Interes>().ToTable("Interes");
        modelBuilder.Entity<Proyecto>().ToTable("Proyecto");
        modelBuilder.Entity<ProyectoTecnologia>().ToTable("ProyectoTecnologia");
        modelBuilder.Entity<Solicitud>().ToTable("Solicitud");
        modelBuilder.Entity<Tecnologia>().ToTable("Tecnologia");
        modelBuilder.Entity<Usuario>().ToTable("Usuario");
        modelBuilder.Entity<UsuarioCompetencia>().ToTable("UsuarioCompetencia");
        modelBuilder.Entity<UsuarioInteres>().ToTable("UsuarioInteres");

        // 2. Llaves primarias compuestas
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

        // 3. Relación muchos-a-muchos Usuario <-> Competencia usando UsuarioCompetencia
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Competencias)
            .WithMany()
            .UsingEntity<UsuarioCompetencia>(
                j => j.HasOne<Competencia>().WithMany().HasForeignKey(uc => uc.CompetenciaId),
                j => j.HasOne<Usuario>().WithMany().HasForeignKey(uc => uc.UsuarioId)
            );

        // 4. Relación muchos-a-muchos Usuario <-> Interes usando UsuarioInteres
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Intereses)
            .WithMany()
            .UsingEntity<UsuarioInteres>(
                j => j.HasOne<Interes>().WithMany().HasForeignKey(ui => ui.InteresId),
                j => j.HasOne<Usuario>().WithMany().HasForeignKey(ui => ui.UsuarioId)
            );

        // 5. Relación muchos-a-muchos Iniciativa <-> Usuario (Miembros) usando IniciativaMiembro
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Miembros)
            .WithMany()
            .UsingEntity<IniciativaMiembro>(
                j => j.HasOne<Usuario>().WithMany().HasForeignKey(im => im.MiembroId),
                j => j.HasOne<Iniciativa>().WithMany().HasForeignKey(im => im.IniciativaId)
            );

        // 6. Relación muchos-a-muchos Iniciativa <-> Competencia usando IniciativaCompetencia
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Competencias)
            .WithMany()
            .UsingEntity<IniciativaCompetencia>(
                j => j.HasOne<Competencia>().WithMany().HasForeignKey(ic => ic.CompetenciaId),
                j => j.HasOne<Iniciativa>().WithMany().HasForeignKey(ic => ic.IniciativaId)
            );

        // 7. Relación Iniciativa -> Propietario (sin propiedad de navegación en Iniciativa)
        modelBuilder.Entity<Iniciativa>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.PropietarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}