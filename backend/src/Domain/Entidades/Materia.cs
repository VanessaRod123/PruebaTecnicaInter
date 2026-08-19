namespace PruebaTecnicaInter.Domain.Entidades;

public class Materia : EntidadBase
{
    public const int CreditosPorDefecto = 3;

    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int Creditos { get; set; } = CreditosPorDefecto;

    public int ProfesorId { get; set; }
    public Profesor Profesor { get; set; } = null!;

    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();

    public Materia() { }

    public Materia(string nombre, string codigo, int profesorId, int creditos = CreditosPorDefecto)
    {
        Nombre = nombre;
        Codigo = codigo;
        ProfesorId = profesorId;
        Creditos = creditos;
    }
}
