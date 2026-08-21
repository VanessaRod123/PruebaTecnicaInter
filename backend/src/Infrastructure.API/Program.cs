using Microsoft.OpenApi.Models;
using PruebaTecnicaInter.Infrastructure.API.Extensiones;
using PruebaTecnicaInter.Infrastructure.API.Middlewares;
using PruebaTecnicaInter.Infrastructure.Contexto;
using PruebaTecnicaInter.Infrastructure.Siembra;

var builder = WebApplication.CreateBuilder(args);

// 1. Inyección de Dependencias (Aplicación e Infraestructura)
builder.Services.AgregarServiciosAplicacion();
builder.Services.AgregarServiciosInfraestructura(builder.Configuration);

// 2. Controladores con serialización JSON limpia
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// 3. Documentación Swagger / OpenAPI en Español
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Prueba Técnica Inter - API de Gestión Académica",
        Version = "v1",
        Description = "API RESTful construida con Arquitectura Hexagonal y .NET Core 8 para la gestión de inscripciones, materias y estudiantes."
    });
});

// 4. Política CORS para el Frontend (React con Vite)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontendReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 5. Middleware Global de Manejo de Excepciones
app.UseMiddleware<ManejadorExcepcionesGlobalMiddleware>();

// 6. Configuración del Pipeline HTTP
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gestión Académica v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("PermitirFrontendReact");
app.UseAuthorization();

app.MapControllers();

// 7. Auto-Creación de Tablas y Seeding Idempotente en SQL Server al iniciar
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        logger.LogInformation("Verificando base de datos SQL Server y ejecutando InicializadorBaseDatos...");
        await InicializadorBaseDatos.InicializarAsync(context, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error al inicializar la base de datos SQL Server o durante la siembra de datos.");
    }
}

app.Run();
