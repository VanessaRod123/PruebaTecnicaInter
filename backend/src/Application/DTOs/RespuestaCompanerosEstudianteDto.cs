namespace PruebaTecnicaInter.Application.DTOs;

public class RespuestaCompanerosEstudianteDto
{
    public int EstudianteId { get; set; }
    public string NombreEstudiante { get; set; } = string.Empty;
    public List<MateriaCompanerosDto> ClasesInscritas { get; set; } = new();
}

public class MateriaCompanerosDto
{
    public int MateriaId { get; set; }
    public string NombreMateria { get; set; } = string.Empty;
    public string CodigoMateria { get; set; } = string.Empty;
    public string NombreProfesor { get; set; } = string.Empty;
    public int Creditos { get; set; }
    public int TotalCompaneros => Companeros.Count;

    /// <summary>
    /// Únicamente los nombres de los alumnos con quienes el estudiante compartirá cada clase.
    /// </summary>
    public List<string> Companeros { get; set; } = new();
}
