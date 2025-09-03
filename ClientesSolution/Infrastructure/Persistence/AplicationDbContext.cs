using ClientesSolution.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ClientesSolution.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Usar propiedad auto-implementada evita problemas de mapping con EF Core
        public DbSet<Cliente> Clientes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("Clientes");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.Identificacion)
                      .HasMaxLength(32)
                      .IsRequired();

                entity.Property(e => e.Nombres)
                      .HasMaxLength(120)
                      .IsRequired();

                entity.Property(e => e.Apellidos)
                      .HasMaxLength(120)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasMaxLength(150)
                      .IsRequired(false);

                entity.Property(e => e.Telefono)
                      .HasMaxLength(30)
                      .IsRequired(false);

                // Si en DB usaste SYSUTCDATETIME() como default:
                entity.Property(e => e.FechaRegistro)
                      .HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }
    }
}
