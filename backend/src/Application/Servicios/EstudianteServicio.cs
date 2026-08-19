using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Application.Interfaces;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Excepciones;
using PruebaTecnicaInter.Domain.Interfaces;

namespace PruebaTecnicaInter.Application.Servicios;

public class EstudianteServicio : IEstudianteServicio
{
    private readonly IEstudianteRepositorio _estudianteRepositorio;
    private readonly IMateriaRepositorio _materiaRepositorio;
    private readonly IInscripcionRepositorio _inscripcionRepositorio;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public EstudianteServicio(
        IEstudianteRepositorio estudianteRepositorio,
        IMateriaRepositorio materiaRepositorio,
        IInscripcionRepositorio inscripcionRepositorio,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _estudianteRepositorio = estudianteRepositorio;
        _materiaRepositorio = materiaRepositorio;
        _inscripcionRepositorio = inscripcionRepositorio;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<IEnumerable<EstudianteDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        var estudiantes = await _estudianteRepositorio.ObtenerTodosAsync(cancellationToken);
        return estudiantes.Select(MapearAEstudianteDto);
    }

    public async Task<EstudianteDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudiante = await _estudianteRepositorio.ObtenerPorIdConInscripcionesAsync(id, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada(nameof(Estudiante), id);

        return MapearAEstudianteDto(estudiante);
    }

    public async Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto, CancellationToken cancellationToken = default)
    {
        // Validar unicidad de correo y documento
        var existeCorreo = await _estudianteRepositorio.ObtenerPorCorreoAsync(dto.Correo.Trim(), cancellationToken);
        if (existeCorreo != null)
        {
            throw new ExcepcionReglaNegocio($"Ya existe un estudiante registrado con el correo electrónico '{dto.Correo}'.");
        }

        var existeDoc = await _estudianteRepositorio.ObtenerPorNumeroDocumentoAsync(dto.NumeroDocumento.Trim(), cancellationToken);
        if (existeDoc != null)
        {
            throw new ExcepcionReglaNegocio($"Ya existe un estudiante registrado con el número de documento '{dto.NumeroDocumento}'.");
        }

        // Obtener las materias seleccionadas con sus profesores
        var idsMaterias = dto.MateriaIds?.Distinct().ToList() ?? new List<int>();
        var materias = (await _materiaRepositorio.ObtenerPorIdsConProfesoresAsync(idsMaterias, cancellationToken)).ToList();

        if (materias.Count != idsMaterias.Count)
        {
            throw new ExcepcionReglaNegocio("Una o más materias seleccionadas no existen en el catálogo académico.");
        }

        // Validación de reglas de dominio estrictas
        Estudiante.ValidarSeleccionMaterias(materias);

        var estudiante = new Estudiante(
            dto.Nombre.Trim(),
            dto.Apellido.Trim(),
            dto.NumeroDocumento.Trim(),
            dto.Correo.Trim().ToLowerInvariant());

        await _unidadDeTrabajo.IniciarTransaccionAsync(cancellationToken);
        try
        {
            await _estudianteRepositorio.AgregarAsync(estudiante, cancellationToken);
            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

            if (materias.Any())
            {
                var inscripciones = materias.Select(m => new Inscripcion(estudiante.Id, m.Id)).ToList();
                await _inscripcionRepositorio.AgregarRangoAsync(inscripciones, cancellationToken);
                await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            }

            await _unidadDeTrabajo.ConfirmarTransaccionAsync(cancellationToken);

            var estudianteCreado = await _estudianteRepositorio.ObtenerPorIdConInscripcionesAsync(estudiante.Id, cancellationToken);
            return MapearAEstudianteDto(estudianteCreado!);
        }
        catch
        {
            await _unidadDeTrabajo.RevertirTransaccionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<EstudianteDto> ActualizarAsync(int id, ActualizarEstudianteDto dto, CancellationToken cancellationToken = default)
    {
        var estudiante = await _estudianteRepositorio.ObtenerPorIdConInscripcionesAsync(id, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada(nameof(Estudiante), id);

        // Validar unicidad si cambió el correo
        if (!string.Equals(estudiante.Correo, dto.Correo.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var existeCorreo = await _estudianteRepositorio.ObtenerPorCorreoAsync(dto.Correo.Trim(), cancellationToken);
            if (existeCorreo != null && existeCorreo.Id != id)
            {
                throw new ExcepcionReglaNegocio($"Ya existe otro estudiante con el correo '{dto.Correo}'.");
            }
        }

        // Validar unicidad si cambió el documento
        if (!string.Equals(estudiante.NumeroDocumento, dto.NumeroDocumento.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var existeDoc = await _estudianteRepositorio.ObtenerPorNumeroDocumentoAsync(dto.NumeroDocumento.Trim(), cancellationToken);
            if (existeDoc != null && existeDoc.Id != id)
            {
                throw new ExcepcionReglaNegocio($"Ya existe otro estudiante con el documento '{dto.NumeroDocumento}'.");
            }
        }

        var idsMaterias = dto.MateriaIds?.Distinct().ToList() ?? new List<int>();
        var materias = (await _materiaRepositorio.ObtenerPorIdsConProfesoresAsync(idsMaterias, cancellationToken)).ToList();

        if (materias.Count != idsMaterias.Count)
        {
            throw new ExcepcionReglaNegocio("Una o más materias seleccionadas no existen en el catálogo académico.");
        }

        // Validación de reglas de dominio estrictas
        Estudiante.ValidarSeleccionMaterias(materias);

        await _unidadDeTrabajo.IniciarTransaccionAsync(cancellationToken);
        try
        {
            estudiante.Nombre = dto.Nombre.Trim();
            estudiante.Apellido = dto.Apellido.Trim();
            estudiante.NumeroDocumento = dto.NumeroDocumento.Trim();
            estudiante.Correo = dto.Correo.Trim().ToLowerInvariant();
            estudiante.FechaActualizacion = DateTime.UtcNow;

            await _estudianteRepositorio.ActualizarAsync(estudiante, cancellationToken);

            // Actualizar inscripciones (reemplazo seguro)
            var inscripcionesExistentes = (await _inscripcionRepositorio.ObtenerPorEstudianteIdAsync(id, cancellationToken)).ToList();
            await _inscripcionRepositorio.EliminarRangoAsync(inscripcionesExistentes, cancellationToken);
            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

            if (materias.Any())
            {
                var nuevasInscripciones = materias.Select(m => new Inscripcion(estudiante.Id, m.Id)).ToList();
                await _inscripcionRepositorio.AgregarRangoAsync(nuevasInscripciones, cancellationToken);
                await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            }

            await _unidadDeTrabajo.ConfirmarTransaccionAsync(cancellationToken);

            var estudianteActualizado = await _estudianteRepositorio.ObtenerPorIdConInscripcionesAsync(id, cancellationToken);
            return MapearAEstudianteDto(estudianteActualizado!);
        }
        catch
        {
            await _unidadDeTrabajo.RevertirTransaccionAsync(cancellationToken);
            throw;
        }
    }

    public async Task EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudiante = await _estudianteRepositorio.ObtenerPorIdAsync(id, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada(nameof(Estudiante), id);

        await _estudianteRepositorio.EliminarAsync(estudiante, cancellationToken);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
    }

    public async Task<RespuestaCompanerosEstudianteDto> ObtenerCompanerosAsync(int estudianteId, CancellationToken cancellationToken = default)
    {
        var estudiante = await _estudianteRepositorio.ObtenerPorIdConInscripcionesAsync(estudianteId, cancellationToken)
            ?? throw new ExcepcionEntidadNoEncontrada(nameof(Estudiante), estudianteId);

        var materiasDelEstudiante = estudiante.Inscripciones.Select(i => i.Materia).Where(m => m != null).ToList();

        // Obtener las inscripciones de compañeros en las mismas materias
        var inscripcionesCompaneros = await _inscripcionRepositorio.ObtenerCompanerosDeEstudianteAsync(estudianteId, cancellationToken);

        var respuesta = new RespuestaCompanerosEstudianteDto
        {
            EstudianteId = estudiante.Id,
            NombreEstudiante = estudiante.NombreCompleto,
            ClasesInscritas = materiasDelEstudiante.Select(m => new MateriaCompanerosDto
            {
                MateriaId = m.Id,
                NombreMateria = m.Nombre,
                CodigoMateria = m.Codigo,
                NombreProfesor = m.Profesor?.NombreCompleto ?? string.Empty,
                Creditos = m.Creditos,
                // ÚNICAMENTE los nombres de los compañeros de clase
                Companeros = inscripcionesCompaneros
                    .Where(ic => ic.MateriaId == m.Id && ic.Estudiante != null)
                    .Select(ic => ic.Estudiante.NombreCompleto)
                    .Distinct()
                    .OrderBy(nombre => nombre)
                    .ToList()
            }).ToList()
        };

        return respuesta;
    }

    private static EstudianteDto MapearAEstudianteDto(Estudiante estudiante)
    {
        var materias = estudiante.Inscripciones?
            .Where(i => i.Materia != null)
            .Select(i => new ResumenMateriaDto
            {
                Id = i.Materia.Id,
                Nombre = i.Materia.Nombre,
                Codigo = i.Materia.Codigo,
                Creditos = i.Materia.Creditos,
                ProfesorId = i.Materia.ProfesorId,
                NombreProfesor = i.Materia.Profesor?.NombreCompleto ?? string.Empty
            }).ToList() ?? new List<ResumenMateriaDto>();

        return new EstudianteDto
        {
            Id = estudiante.Id,
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            NombreCompleto = estudiante.NombreCompleto,
            NumeroDocumento = estudiante.NumeroDocumento,
            Correo = estudiante.Correo,
            FechaCreacion = estudiante.FechaCreacion,
            TotalCreditos = materias.Sum(m => m.Creditos),
            TotalMaterias = materias.Count,
            MateriasInscritas = materias
        };
    }
}
