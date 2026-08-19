namespace PruebaTecnicaInter.Application.DTOs;

public class RespuestaApi<T>
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public T? Datos { get; set; }
    public List<string> Errores { get; set; } = new();

    public static RespuestaApi<T> Correcto(T datos, string mensaje = "Operación exitosa")
    {
        return new RespuestaApi<T>
        {
            Exito = true,
            Mensaje = mensaje,
            Datos = datos
        };
    }

    public static RespuestaApi<T> Fallido(string mensaje, List<string>? errores = null)
    {
        return new RespuestaApi<T>
        {
            Exito = false,
            Mensaje = mensaje,
            Errores = errores ?? new List<string> { mensaje }
        };
    }
}
