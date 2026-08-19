using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Infrastructure.Configuraciones;

public class EstudianteConfiguracion : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.NumeroDocumento)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(e => e.NumeroDocumento)
            .IsUnique()
            .HasDatabaseName("IX_Estudiantes_NumeroDocumento");

        builder.Property(e => e.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(e => e.Correo)
            .IsUnique()
            .HasDatabaseName("IX_Estudiantes_Correo");

        builder.Property(e => e.FechaCreacion)
            .IsRequired();

        builder.Property(e => e.FechaActualizacion)
            .IsRequired(false);

        // Relación 1 a N con Inscripciones
        builder.HasMany(e => e.Inscripciones)
            .WithOne(i => i.Estudiante)
            .HasForeignKey(i => i.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
