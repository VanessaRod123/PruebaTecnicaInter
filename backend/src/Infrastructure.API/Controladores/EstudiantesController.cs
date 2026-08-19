using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Application.Interfaces;

namespace PruebaTecnicaInter.Infrastructure.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EstudiantesController : ControllerBase
{
    private readonly IEstudianteServicio _estudianteServicio;

    public EstudiantesController(IEstudianteServicio estudianteServicio)
    {
        _estudianteServicio = estudianteServicio;
    }

    /// <summary>
    /// Obtiene todos los estudiantes registrados junto con sus materias y créditos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(RespuestaApi<IEnumerable<EstudianteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodos(CancellationToken cancellationToken)
    {
        var estudiantes = await _estudianteServicio.ObtenerTodosAsync(cancellationToken);
        return Ok(RespuestaApi<IEnumerable<EstudianteDto>>.Ok(estudiantes, "Estudiantes obtenidos exitosamente"));
    }

    /// <summary>
    /// Obtiene el detalle de un estudiante por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespuestaApi<EstudianteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var estudiante = await _estudianteServicio.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(RespuestaApi<EstudianteDto>.Ok(estudiante, "Estudiante encontrado"));
    }

    /// <summary>
    /// Registra un nuevo estudiante validando las reglas de negocio (máx. 3 materias de profesores diferentes).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(RespuestaApi<EstudianteDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear([FromBody] CrearEstudianteDto dto, CancellationToken cancellationToken)
    {
        var creado = await _estudianteServicio.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = creado.Id },
            RespuestaApi<EstudianteDto>.Ok(creado, "Estudiante registrado exitosamente"));
    }

    /// <summary>
    /// Actualiza la información y materias inscritas de un estudiante existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(RespuestaApi<EstudianteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarEstudianteDto dto, CancellationToken cancellationToken)
    {
        var actualizado = await _estudianteServicio.ActualizarAsync(id, dto, cancellationToken);
        return Ok(RespuestaApi<EstudianteDto>.Ok(actualizado, "Estudiante actualizado exitosamente"));
    }

    /// <summary>
    /// Elimina un estudiante y sus inscripciones correspondientes.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        await _estudianteServicio.EliminarAsync(id, cancellationToken);
        return Ok(RespuestaApi<object>.Ok(null, "Estudiante eliminado exitosamente"));
    }

    /// <summary>
    /// Obtiene las materias inscritas por el estudiante y los nombres de sus compañeros de clase en cada materia.
    /// </summary>
    [HttpGet("{id:int}/companeros")]
    [ProducesResponseType(typeof(RespuestaApi<RespuestaCompanerosEstudianteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerCompaneros(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _estudianteServicio.ObtenerCompanerosAsync(id, cancellationToken);
        return Ok(RespuestaApi<RespuestaCompanerosEstudianteDto>.Ok(respuesta, "Compañeros de clase obtenidos exitosamente"));
    }
}
