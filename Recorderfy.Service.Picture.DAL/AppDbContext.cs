using Microsoft.EntityFrameworkCore;
using Recorderfy.Service.Picture.Model;

namespace Recorderfy.Service.Picture.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Foto> Fotos => Set<Foto>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Foto>(entity =>
            {
                entity.ToTable("foto");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.NombreOriginal).HasColumnName("nombre_original");
                entity.Property(e => e.NombreAsignado).HasColumnName("nombre_asignado");
                entity.Property(e => e.TipoFoto).HasColumnName("tipo_foto");
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion");
                entity.Property(e => e.AccessUrl).HasColumnName("access_url");
                entity.Property(e => e.Metadata).HasColumnName("metadata");
                entity.Property(e => e.CreadoEn).HasColumnName("creado_en");
                entity.Property(e => e.ActualizadoEn).HasColumnName("actualizado_en");
                entity.HasIndex(e => e.UsuarioId).HasDatabaseName("idx_foto_usuario");
            });
        }
    }
}
