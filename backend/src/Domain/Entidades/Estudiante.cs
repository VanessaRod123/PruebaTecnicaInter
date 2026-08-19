using PruebaTecnicaInter.Domain.Excepciones;

namespace PruebaTecnicaInter.Domain.Entidades;

public class Estudiante : EntidadBase
{
    public const int MaximoMateriasPermitidas = 3;
    public const int MaximoCreditosPermitidos = 9;

    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();

    public Estudiante() { }

    public Estudiante(string nombre, string apellido, string numeroDocumento, string correo)
    {
        Nombre = nombre;
        Apellido = apellido;
        NumeroDocumento = numeroDocumento;
        Correo = correo;
    }

    /// <summary>
    /// Valida las reglas de negocio estrictas del dominio para la selección de materias:
    /// 1. Un estudiante solo puede seleccionar un máximo de 3 materias (9 créditos).
    /// 2. Un estudiante NO puede inscribir materias que sean dictadas por el mismo profesor (cada materia debe pertenecer a un profesor distinto).
    /// </summary>
    public static void ValidarSeleccionMaterias(IEnumerable<Materia> materias)
    {
        var listaMaterias = materias?.ToList() ?? new List<Materia>();

        if (listaMaterias.Count > MaximoMateriasPermitidas)
        {
            throw new ExcepcionReglaNegocio(
                $"Un estudiante solo puede seleccionar un máximo de {MaximoMateriasPermitidas} materias ({MaximoCreditosPermitidos} créditos). Intentaste seleccionar {listaMaterias.Count}.");
        }

        // Validar que no existan materias dictadas por el mismo profesor
        var profesoresDuplicados = listaMaterias
            .GroupBy(m => m.ProfesorId)
            .Where(g => g.Count() > 1)
            .ToList();

        if (profesoresDuplicados.Any())
        {
            var nombresProfesores = string.Join(", ", profesoresDuplicados.Select(g =>
                g.First().Profesor != null
                    ? g.First().Profesor.NombreCompleto
                    : $"Profesor con ID {g.Key}"));

            throw new ExcepcionReglaNegocio(
                $"Un estudiante no puede inscribir materias que sean dictadas por el mismo profesor ({nombresProfesores}). Cada materia seleccionada debe pertenecer a un profesor distinto.");
        }
    }
}
