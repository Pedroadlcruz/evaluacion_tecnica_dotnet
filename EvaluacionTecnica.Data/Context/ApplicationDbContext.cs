using EvaluacionTecnica.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionTecnica.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map to singular table names to match SQL script
            modelBuilder.Entity<Usuario>().ToTable("USUARIO");
            modelBuilder.Entity<Role>().ToTable("ROLE");

            // Unique constraints
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Cedula)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Usuario_Nombre)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Nombre)
                .IsUnique();

            // Default values are handled in the entity class properties, 
            // but can also be enforced here if needed.
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Usuario_Transaccion)
                .HasDefaultValue("USER");
            
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Fecha_Transaccion)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Role>()
                .Property(r => r.Usuario_Transaccion)
                .HasDefaultValue("USER");

            modelBuilder.Entity<Role>()
                .Property(r => r.Fecha_Transaccion)
                .HasDefaultValueSql("SYSDATETIME()");

            // Index for Fecha_Nacimiento
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Fecha_Nacimiento);
        }
    }
}
