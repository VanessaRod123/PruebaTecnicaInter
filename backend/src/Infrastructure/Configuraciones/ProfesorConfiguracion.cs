using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Infrastructure.Configuraciones;

public class ProfesorConfiguracion : IEntityTypeConfiguration<Profesor>
{
    public void Configure(EntityTypeBuilder<Profesor> builder)
    {
        builder.ToTable("Profesores");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(p => p.Correo)
            .IsUnique()
            .HasDatabaseName("IX_Profesores_Correo");

        builder.Property(p => p.FechaCreacion)
            .IsRequired();

        builder.Property(p => p.FechaActualizacion)
            .IsRequired(false);

        // Relación 1 a N con Materias
        builder.HasMany(p => p.Materias)
            .WithOne(m => m.Profesor)
            .HasForeignKey(m => m.ProfesorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
