using FluentAssertions;
using Moq;
using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Application.Interfaces;
using PruebaTecnicaInter.Application.Servicios;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Excepciones;
using PruebaTecnicaInter.Domain.Interfaces;
using Xunit;

namespace PruebaTecnicaInter.UnitTests;

public class PruebasDominioYAplicacion
{
    [Fact]
    public void ValidarSeleccionMaterias_CuandoSeleccionaMasDeTresMaterias_DebeLanzarExcepcionReglaNegocio()
    {
        // Arrange
        var materias = new List<Materia>
        {
            new("Materia 1", "M1", 1, 3),
            new("Materia 2", "M2", 2, 3),
            new("Materia 3", "M3", 3, 3),
            new("Materia 4", "M4", 4, 3)
        };

        // Act
        var accion = () => Estudiante.ValidarSeleccionMaterias(materias);

        // Assert
        accion.Should().Throw<ExcepcionReglaNegocio>()
            .WithMessage("*máximo de 3 materias*");
    }

    [Fact]
    public void ValidarSeleccionMaterias_CuandoMateriasPertenecenAlMismoProfesor_DebeLanzarExcepcionReglaNegocio()
    {
        // Arrange (Profesor ID 1 repetido)
        var prof1 = new Profesor("Alan", "Turing", "alan@mail.com") { Id = 1 };
        var materias = new List<Materia>
        {
            new("Estructuras de Datos", "EDA-101", 1, 3) { Profesor = prof1 },
            new("Teoría de Computación", "TCO-102", 1, 3) { Profesor = prof1 },
            new("Arquitectura Software", "ARQ-201", 2, 3)
        };

        // Act
        var accion = () => Estudiante.ValidarSeleccionMaterias(materias);

        // Assert
        accion.Should().Throw<ExcepcionReglaNegocio>()
            .WithMessage("*mismo profesor*");
    }

    [Fact]
    public void ValidarSeleccionMaterias_CuandoMateriasSonValidas_NoDebeLanzarExcepcion()
    {
        // Arrange (3 materias con 3 profesores distintos)
        var materias = new List<Materia>
        {
            new("Materia 1", "M1", 1, 3),
            new("Materia 2", "M2", 2, 3),
            new("Materia 3", "M3", 3, 3)
        };

        // Act
        var accion = () => Estudiante.ValidarSeleccionMaterias(materias);

        // Assert
        accion.Should().NotThrow();
    }

    [Fact]
    public async Task ObtenerCompanerosAsync_DebeRetornarUnicamenteNombresDeCompanerosPorCadaMateria()
    {
        // Arrange
        var estudianteMock = new Estudiante("Carlos", "Gómez", "123456", "carlos@mail.com") { Id = 10 };
        var materia1 = new Materia("Estructuras de Datos", "EDA-101", 1, 3) { Id = 101, Profesor = new Profesor("Alan", "Turing", "alan@mail.com") };
        var materia2 = new Materia("Arquitectura Software", "ARQ-201", 2, 3) { Id = 102, Profesor = new Profesor("Ada", "Lovelace", "ada@mail.com") };

        estudianteMock.Inscripciones = new List<Inscripcion>
        {
            new(10, 101) { Materia = materia1 },
            new(10, 102) { Materia = materia2 }
        };

        var companero1 = new Estudiante("Ana", "Martínez", "987", "ana@mail.com") { Id = 20 };
        var companero2 = new Estudiante("Pedro", "Pérez", "654", "pedro@mail.com") { Id = 30 };

        var inscripcionesCompaneros = new List<Inscripcion>
        {
            new(20, 101) { Estudiante = companero1, MateriaId = 101 },
            new(30, 101) { Estudiante = companero2, MateriaId = 101 },
            new(20, 102) { Estudiante = companero1, MateriaId = 102 }
        };

        var mockEstudianteRepo = new Mock<IEstudianteRepositorio>();
        var mockMateriaRepo = new Mock<IMateriaRepositorio>();
        var mockInscripcionRepo = new Mock<IInscripcionRepositorio>();
        var mockUnitOfWork = new Mock<IUnidadDeTrabajo>();

        mockEstudianteRepo.Setup(r => r.ObtenerPorIdConInscripcionesAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estudianteMock);

        mockInscripcionRepo.Setup(r => r.ObtenerCompanerosDeEstudianteAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inscripcionesCompaneros);

        var servicio = new EstudianteServicio(
            mockEstudianteRepo.Object,
            mockMateriaRepo.Object,
            mockInscripcionRepo.Object,
            mockUnitOfWork.Object);

        // Act
        var resultado = await servicio.ObtenerCompanerosAsync(10);

        // Assert
        resultado.Should().NotBeNull();
        resultado.EstudianteId.Should().Be(10);
        resultado.ClasesInscritas.Should().HaveCount(2);

        var clase1 = resultado.ClasesInscritas.First(c => c.MateriaId == 101);
        clase1.Companeros.Should().HaveCount(2);
        clase1.Companeros.Should().Contain(new[] { "Ana Martínez", "Pedro Pérez" });

        var clase2 = resultado.ClasesInscritas.First(c => c.MateriaId == 102);
        clase2.Companeros.Should().HaveCount(1);
        clase2.Companeros.Should().Contain("Ana Martínez");
    }
}
