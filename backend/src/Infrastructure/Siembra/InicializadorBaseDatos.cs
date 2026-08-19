using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Siembra;

public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(ApplicationDbContext context, ILogger? logger = null)
    {
        try
        {
            // Verifica y crea la base de datos y tablas si no existen
            var creada = await context.Database.EnsureCreatedAsync();
            if (creada)
            {
                logger?.LogInformation("Base de datos y tablas creadas exitosamente.");
            }

            // Si ya existen profesores o materias, no duplicar (Idempotente)
            if (await context.Profesores.AnyAsync() || await context.Materias.AnyAsync())
            {
                logger?.LogInformation("La base de datos ya contiene registros iniciales. Omitiendo Seeding.");
                return;
            }

            logger?.LogInformation("Iniciando sembrado de 5 profesores y 10 materias...");

            // 1. Crear los 5 Profesores
            var profTuring = new Profesor("Alan", "Turing", "alan.turing@universidad.edu");
            var profLovelace = new Profesor("Ada", "Lovelace", "ada.lovelace@universidad.edu");
            var profDijkstra = new Profesor("Edsger", "Dijkstra", "edsger.dijkstra@universidad.edu");
            var profHamilton = new Profesor("Margaret", "Hamilton", "margaret.hamilton@universidad.edu");
            var profKnuth = new Profesor("Donald", "Knuth", "donald.knuth@universidad.edu");

            var profesores = new List<Profesor>
            {
                profTuring,
                profLovelace,
                profDijkstra,
                profHamilton,
                profKnuth
            };

            await context.Profesores.AddRangeAsync(profesores);
            await context.SaveChangesAsync();

            // 2. Crear las 10 Materias (2 por cada profesor, 3 créditos cada una)
            var materias = new List<Materia>
            {
                // Materias Profesor 1: Alan Turing
                new Materia("Estructuras de Datos y Algoritmos", "EDA-101", profTuring.Id, 3),
                new Materia("Teoría de la Computación", "TCO-102", profTuring.Id, 3),

                // Materias Profesor 2: Ada Lovelace
                new Materia("Arquitectura de Software y Patrones", "ARQ-201", profLovelace.Id, 3),
                new Materia("Programación Orientada a Objetos Avanzada", "POO-202", profLovelace.Id, 3),

                // Materias Profesor 3: Edsger Dijkstra
                new Materia("Sistemas Distribuidos y Redes", "SDR-301", profDijkstra.Id, 3),
                new Materia("Algoritmos de Optimización y Grafos", "AOG-302", profDijkstra.Id, 3),

                // Materias Profesor 4: Margaret Hamilton
                new Materia("Ingeniería de Software Crítico y Confiabilidad", "ISC-401", profHamilton.Id, 3),
                new Materia("Metodologías Ágiles y DevOps", "MAD-402", profHamilton.Id, 3),

                // Materias Profesor 5: Donald Knuth
                new Materia("Análisis de Complejidad y Algorítmica", "ACA-501", profKnuth.Id, 3),
                new Materia("Compiladores y Lenguajes de Programación", "CLP-502", profKnuth.Id, 3)
            };

            await context.Materias.AddRangeAsync(materias);
            await context.SaveChangesAsync();

            logger?.LogInformation("Siembra completada: 5 profesores y 10 materias registradas con éxito.");
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "Ocurrió un error durante la inicialización y siembra de la base de datos.");
            throw;
        }
    }
}
