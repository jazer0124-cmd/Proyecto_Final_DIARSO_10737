using Microsoft.EntityFrameworkCore;
using SistemaMetro.Models;

namespace SistemaMetro.Data
{
    public class SistemaMetroContext : DbContext
    {
        public SistemaMetroContext(DbContextOptions<SistemaMetroContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Rol> Rol { get; set; }
        public virtual DbSet<Tarjeta> Tarjeta { get; set; }
        public virtual DbSet<TipoTarjeta> TipoTarjeta { get; set; }
        public virtual DbSet<Transaccion> Transaccion { get; set; }
        public virtual DbSet<Usuario> Usuario { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasIndex(e => e.DNI).IsUnique();
            });

            modelBuilder.Entity<Tarjeta>(entity =>
            {
                entity.HasIndex(e => e.NumeroTarjeta).IsUnique();
                entity.Property(e => e.Saldo).HasColumnType("decimal(10, 2)");
            });

            modelBuilder.Entity<TipoTarjeta>(entity =>
            {
                entity.Property(e => e.Tarifa).HasColumnType("decimal(10, 2)");
            });

            modelBuilder.Entity<Transaccion>(entity =>
            {
                entity.Property(e => e.Monto).HasColumnType("decimal(10, 2)");
            });
        }
    }
}