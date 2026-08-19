namespace PruebaTecnicaInter.Domain.Entidades;

public class Inscripcion : EntidadBase
{
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;

    public int MateriaId { get; set; }
    public Materia Materia { get; set; } = null!;

    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

    public Inscripcion() { }

    public Inscripcion(int estudianteId, int materiaId)
    {
        EstudianteId = estudianteId;
        MateriaId = materiaId;
        FechaInscripcion = DateTime.UtcNow;
    }
}
