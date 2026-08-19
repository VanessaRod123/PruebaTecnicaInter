namespace PruebaTecnicaInter.Application.DTOs;

public class EstudianteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public int TotalCreditos { get; set; }
    public int TotalMaterias { get; set; }
    public List<ResumenMateriaDto> MateriasInscritas { get; set; } = new();
}

public class CrearEstudianteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public List<int> MateriaIds { get; set; } = new();
}

public class ActualizarEstudianteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public List<int> MateriaIds { get; set; } = new();
}
