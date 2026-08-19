namespace PruebaTecnicaInter.Domain.Excepciones;

public class ExcepcionDominio : Exception
{
    public ExcepcionDominio(string mensaje) : base(mensaje)
    {
    }

    public ExcepcionDominio(string mensaje, Exception excepcionInterna) : base(mensaje, excepcionInterna)
    {
    }
}

public class ExcepcionReglaNegocio : ExcepcionDominio
{
    public ExcepcionReglaNegocio(string mensaje) : base(mensaje)
    {
    }
}

public class ExcepcionEntidadNoEncontrada : ExcepcionDominio
{
    public ExcepcionEntidadNoEncontrada(string nombreEntidad, object clave)
        : base($"No se encontró la entidad '{nombreEntidad}' con el identificador '{clave}'.")
    {
    }
}
