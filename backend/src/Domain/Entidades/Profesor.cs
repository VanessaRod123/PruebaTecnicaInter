namespace PruebaTecnicaInter.Domain.Entidades;

public class Profesor : EntidadBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    public ICollection<Materia> Materias { get; set; } = new List<Materia>();

    public Profesor() { }

    public Profesor(string nombre, string apellido, string correo)
    {
        Nombre = nombre;
        Apellido = apellido;
        Correo = correo;
    }
}
