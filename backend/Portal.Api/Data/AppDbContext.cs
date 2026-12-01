using Microsoft.EntityFrameworkCore;
using Portal.Api.Models;

namespace Portal.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Comunicado> Comunicados => Set<Comunicado>();

    public DbSet<Comentario> Comentarios => Set<Comentario>();

    public DbSet<MensajeContacto> MensajesContacto => Set<MensajeContacto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Correo)
            .IsUnique();

        modelBuilder.Entity<Comunicado>()
            .HasOne(c => c.Autor)
            .WithMany(u => u.Comunicados)
            .HasForeignKey(c => c.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Comentario>()
            .HasOne(c => c.Comunicado)
            .WithMany(c => c.Comentarios)
            .HasForeignKey(c => c.ComunicadoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Comentario>()
            .HasOne(c => c.Usuario)
            .WithMany(u => u.Comentarios)
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
