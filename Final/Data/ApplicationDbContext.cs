using Microsoft.EntityFrameworkCore;
using Final.Models;

namespace Final.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.HasKey(e => e.IdEstudiante);
                entity.Property(e => e.NombreCompleto).HasMaxLength(120).IsRequired();
                entity.Property(e => e.Matricula).HasMaxLength(15).IsRequired();
                entity.HasIndex(e => e.Matricula).IsUnique();
                entity.Property(e => e.Carrera).HasMaxLength(80).IsRequired();
                entity.Property(e => e.Correo).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<Materia>(entity =>
            {
                entity.HasKey(m => m.IdMateria);
                entity.Property(m => m.NombreMateria).HasMaxLength(100).IsRequired();
                entity.Property(m => m.Semestre).HasMaxLength(10).IsRequired();
                entity.Property(m => m.ProfesorAsignado).HasMaxLength(100).IsRequired(false);
            });

            modelBuilder.Entity<Inscripcion>(entity =>
            {
                entity.HasKey(i => i.IdInscripcion);
                entity.Property(i => i.Periodo).HasMaxLength(20).IsRequired();
                entity.Property(i => i.Estado).HasMaxLength(20).IsRequired();
                entity.HasOne(i => i.Estudiante)
                      .WithMany(e => e.Inscripciones)
                      .HasForeignKey(i => i.IdEstudiante)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Materia)
                      .WithMany(m => m.Inscripciones)
                      .HasForeignKey(i => i.IdMateria)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
