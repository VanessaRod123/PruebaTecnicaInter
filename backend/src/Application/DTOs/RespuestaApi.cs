namespace PruebaTecnicaInter.Application.DTOs;

public class RespuestaApi<T>
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public T? Datos { get; set; }
    public List<string> Errores { get; set; } = new();

    public static RespuestaApi<T> Ok(T? datos, string mensaje = "Operación exitosa")
    {
        return new RespuestaApi<T>
        {
            Exito = true,
            Mensaje = mensaje,
            Datos = datos
        };
    }

    public static RespuestaApi<T> Correcto(T? datos, string mensaje = "Operación exitosa") => Ok(datos, mensaje);

    public static RespuestaApi<T> Fallo(string mensaje, IEnumerable<string>? errores = null)
    {
        return new RespuestaApi<T>
        {
            Exito = false,
            Mensaje = mensaje,
            Errores = errores?.ToList() ?? new List<string> { mensaje }
        };
    }

    public static RespuestaApi<T> Fallido(string mensaje, List<string>? errores = null) => Fallo(mensaje, errores);
}
