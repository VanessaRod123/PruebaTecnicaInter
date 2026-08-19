using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Infrastructure.Configuraciones;

public class MateriaConfiguracion : IEntityTypeConfiguration<Materia>
{
    public void Configure(EntityTypeBuilder<Materia> builder)
    {
        builder.ToTable("Materias");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(m => m.Codigo)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.Codigo)
            .IsUnique()
            .HasDatabaseName("IX_Materias_Codigo");

        builder.Property(m => m.Creditos)
            .IsRequired()
            .HasDefaultValue(3);

        builder.Property(m => m.ProfesorId)
            .IsRequired();

        builder.Property(m => m.FechaCreacion)
            .IsRequired();

        builder.Property(m => m.FechaActualizacion)
            .IsRequired(false);

        // Relación N a 1 con Profesor
        builder.HasOne(m => m.Profesor)
            .WithMany(p => p.Materias)
            .HasForeignKey(m => m.ProfesorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación 1 a N con Inscripciones
        builder.HasMany(m => m.Inscripciones)
            .WithOne(i => i.Materia)
            .HasForeignKey(i => i.MateriaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
