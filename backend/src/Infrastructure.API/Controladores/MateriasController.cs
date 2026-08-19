using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Application.Interfaces;

namespace PruebaTecnicaInter.Infrastructure.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MateriasController : ControllerBase
{
    private readonly IMateriaServicio _materiaServicio;

    public MateriasController(IMateriaServicio materiaServicio)
    {
        _materiaServicio = materiaServicio;
    }

    /// <summary>
    /// Obtiene el catálogo completo de las 10 materias y sus docentes asignados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(RespuestaApi<IEnumerable<MateriaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodas(CancellationToken cancellationToken)
    {
        var materias = await _materiaServicio.ObtenerTodasAsync(cancellationToken);
        return Ok(RespuestaApi<IEnumerable<MateriaDto>>.Ok(materias, "Materias obtenidas exitosamente"));
    }

    /// <summary>
    /// Obtiene el detalle de una materia por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespuestaApi<MateriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var materia = await _materiaServicio.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(RespuestaApi<MateriaDto>.Ok(materia, "Materia encontrada"));
    }
}

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProfesoresController : ControllerBase
{
    private readonly IProfesorServicio _profesorServicio;

    public ProfesoresController(IProfesorServicio profesorServicio)
    {
        _profesorServicio = profesorServicio;
    }

    /// <summary>
    /// Obtiene los 5 profesores registrados y sus materias dictadas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(RespuestaApi<IEnumerable<ProfesorDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodos(CancellationToken cancellationToken)
    {
        var profesores = await _profesorServicio.ObtenerTodosAsync(cancellationToken);
        return Ok(RespuestaApi<IEnumerable<ProfesorDto>>.Ok(profesores, "Profesores obtenidos exitosamente"));
    }

    /// <summary>
    /// Obtiene el detalle de un profesor por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespuestaApi<ProfesorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var profesor = await _profesorServicio.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(RespuestaApi<ProfesorDto>.Ok(profesor, "Profesor encontrado"));
    }
}
