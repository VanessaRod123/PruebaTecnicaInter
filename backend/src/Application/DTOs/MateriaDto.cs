namespace PruebaTecnicaInter.Application.DTOs;

public class MateriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int Creditos { get; set; }
    public int ProfesorId { get; set; }
    public string NombreProfesor { get; set; } = string.Empty;
    public string CorreoProfesor { get; set; } = string.Empty;
}

public class ResumenMateriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int Creditos { get; set; }
    public int ProfesorId { get; set; }
    public string NombreProfesor { get; set; } = string.Empty;
}

public class ProfesorDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public List<ResumenMateriaDto> Materias { get; set; } = new();
}
