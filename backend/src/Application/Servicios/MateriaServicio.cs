using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Application.Interfaces;
using PruebaTecnicaInter.Domain.Excepciones;
using PruebaTecnicaInter.Domain.Interfaces;

namespace PruebaTecnicaInter.Application.Servicios;

public class MateriaServicio : IMateriaServicio
{
    private readonly IMateriaRepositorio _materiaRepositorio;

    public MateriaServicio(IMateriaRepositorio materiaRepositorio)
    {
        _materiaRepositorio = materiaRepositorio;
    }

    public async Task<IEnumerable<MateriaDto>> ObtenerTodasAsync(CancellationToken cancellationToken = default)
    {
        var materias = await _materiaRepositorio.ObtenerTodasConProfesoresAsync(cancellationToken);
        return materias.Select(m => new MateriaDto
        {
            Id = m.Id,
            Nombre = m.Nombre,
            Codigo = m.Codigo,
            Creditos = m.Creditos,
            ProfesorId = m.ProfesorId,
            NombreProfesor = m.Profesor?.NombreCompleto ?? string.Empty,
            CorreoProfesor = m.Profesor?.Correo ?? string.Empty
        });
    }

    public async Task<MateriaDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var materia = await _materiaRepositorio.ObtenerPorIdConProfesorAsync(id, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada("Materia", id);

        return new MateriaDto
        {
            Id = materia.Id,
            Nombre = materia.Nombre,
            Codigo = materia.Codigo,
            Creditos = materia.Creditos,
            ProfesorId = materia.ProfesorId,
            NombreProfesor = materia.Profesor?.NombreCompleto ?? string.Empty,
            CorreoProfesor = materia.Profesor?.Correo ?? string.Empty
        };
    }
}

public class ProfesorServicio : IProfesorServicio
{
    private readonly IProfesorRepositorio _profesorRepositorio;

    public ProfesorServicio(IProfesorRepositorio profesorRepositorio)
    {
        _profesorRepositorio = profesorRepositorio;
    }

    public async Task<IEnumerable<ProfesorDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        var profesores = await _profesorRepositorio.ObtenerTodosConMateriasAsync(cancellationToken);
        return profesores.Select(p => new ProfesorDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Apellido = p.Apellido,
            NombreCompleto = p.NombreCompleto,
            Correo = p.Correo,
            Materias = p.Materias?.Select(m => new ResumenMateriaDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Codigo = m.Codigo,
                Creditos = m.Creditos,
                ProfesorId = p.Id,
                NombreProfesor = p.NombreCompleto
            }).ToList() ?? new List<ResumenMateriaDto>()
        });
    }

    public async Task<ProfesorDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var profesor = await _profesorRepositorio.ObtenerPorIdAsync(id, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada("Profesor", id);

        return new ProfesorDto
        {
            Id = profesor.Id,
            Nombre = profesor.Nombre,
            Apellido = profesor.Apellido,
            NombreCompleto = profesor.NombreCompleto,
            Correo = profesor.Correo,
            Materias = profesor.Materias?.Select(m => new ResumenMateriaDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Codigo = m.Codigo,
                Creditos = m.Creditos,
                ProfesorId = profesor.Id,
                NombreProfesor = profesor.NombreCompleto
            }).ToList() ?? new List<ResumenMateriaDto>()
        };
    }
}
