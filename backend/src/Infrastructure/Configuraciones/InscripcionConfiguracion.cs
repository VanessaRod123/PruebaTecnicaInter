using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Infrastructure.Configuraciones;

public class InscripcionConfiguracion : IEntityTypeConfiguration<Inscripcion>
{
    public void Configure(EntityTypeBuilder<Inscripcion> builder)
    {
        builder.ToTable("Inscripciones");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.EstudianteId)
            .IsRequired();

        builder.Property(i => i.MateriaId)
            .IsRequired();

        // Índice compuesto único para evitar que un estudiante se inscriba dos veces en la misma materia
        builder.HasIndex(i => new { i.EstudianteId, i.MateriaId })
            .IsUnique()
            .HasDatabaseName("IX_Inscripciones_Estudiante_Materia");

        builder.Property(i => i.FechaInscripcion)
            .IsRequired();

        builder.Property(i => i.FechaCreacion)
            .IsRequired();

        builder.Property(i => i.FechaActualizacion)
            .IsRequired(false);

        // Relación N a 1 con Estudiante
        builder.HasOne(i => i.Estudiante)
            .WithMany(e => e.Inscripciones)
            .HasForeignKey(i => i.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación N a 1 con Materia
        builder.HasOne(i => i.Materia)
            .WithMany(m => m.Inscripciones)
            .HasForeignKey(i => i.MateriaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
