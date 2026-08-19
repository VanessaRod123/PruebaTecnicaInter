using System.Net;
using System.Text.Json;
using PruebaTecnicaInter.Application.DTOs;
using PruebaTecnicaInter.Domain.Excepciones;

namespace PruebaTecnicaInter.Infrastructure.API.Middlewares;

public class ManejadorExcepcionesGlobalMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejadorExcepcionesGlobalMiddleware> _logger;

    public ManejadorExcepcionesGlobalMiddleware(RequestDelegate next, ILogger<ManejadorExcepcionesGlobalMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción no controlada capturada en el middleware: {Message}", ex.Message);
            await ManejarExcepcionAsync(context, ex);
        }
    }

    private static Task ManejarExcepcionAsync(HttpContext context, Exception excepcion)
    {
        context.Response.ContentType = "application/json";

        var (codigoEstado, mensaje) = excepcion switch
        {
            ExcepcionEntidadNoEncontrada noEncontrada => (HttpStatusCode.NotFound, noEncontrada.Message),
            ExcepcionReglaNegocio reglaNegocio => (HttpStatusCode.BadRequest, reglaNegocio.Message),
            ExcepcionDominio dominio => (HttpStatusCode.BadRequest, dominio.Message),
            ArgumentException argEx => (HttpStatusCode.BadRequest, argEx.Message),
            InvalidOperationException opEx => (HttpStatusCode.Conflict, opEx.Message),
            _ => (HttpStatusCode.InternalServerError, "Ocurrió un error interno en el servidor. Por favor, intente nuevamente más tarde.")
        };

        context.Response.StatusCode = (int)codigoEstado;

        var respuesta = RespuestaApi<object>.Fallo(mensaje, new[] { excepcion.Message });
        var json = JsonSerializer.Serialize(respuesta, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }
}
