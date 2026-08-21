# Solución Técnica: Sistema de Gestión Académica e Inscripciones

Esta solución implementa una plataforma completa de gestión académica universitaria siguiendo los más altos estándares de desarrollo, arquitectura de software, persistencia en **Microsoft SQL Server**, contenedorización con **Docker** y diseño visual, **completamente en español**.

---

## 🏛️ 1. Arquitectura del Backend (.NET Core 8 Web API)

El backend está desarrollado bajo el patrón de **Arquitectura Hexagonal (Puertos y Adaptadores)**, garantizando desacoplamiento total entre las reglas de negocio y las tecnologías de persistencia/comunicación:

```
backend/
├── src/
│   ├── Domain/                      # NÚCLEO DEL DOMINIO (100% en Español, sin dependencias externas)
│   │   ├── Entidades/               # EntidadBase, Estudiante, Profesor, Materia, Inscripcion
│   │   ├── Excepciones/             # ExcepcionDominio, ExcepcionReglaNegocio, ExcepcionEntidadNoEncontrada
│   │   └── Interfaces/              # IEstudianteRepositorio, IMateriaRepositorio, IProfesorRepositorio, IInscripcionRepositorio, IUnidadDeTrabajo
│   │
│   ├── Application/                 # CASOS DE USO Y ORQUESTACIÓN
│   │   ├── DTOs/                    # EstudianteDto, CrearEstudianteDto, ActualizarEstudianteDto, MateriaDto, ProfesorDto, RespuestaCompanerosEstudianteDto, RespuestaApi
│   │   ├── Interfaces/              # IEstudianteServicio, IMateriaServicio, IProfesorServicio
│   │   └── Servicios/               # EstudianteServicio, MateriaServicio, ProfesorServicio
│   │
│   ├── Infrastructure/              # ADAPTADORES DE PERSISTENCIA
│   │   ├── Contexto/                # ApplicationDbContext (EF Core con Microsoft SQL Server)
│   │   ├── Configuraciones/         # EstudianteConfiguracion, ProfesorConfiguracion, MateriaConfiguracion, InscripcionConfiguracion
│   │   ├── Repositorios/            # EstudianteRepositorio, MateriaRepositorio, ProfesorRepositorio, InscripcionRepositorio, UnidadDeTrabajo
│   │   └── Siembra/                 # InicializadorBaseDatos (Siembra automática e idempotente)
│   │
│   └── Infrastructure.API/          # ADAPTADOR PRIMARIO / ENTRADA REST
│       ├── Controladores/           # EstudiantesController, MateriasController, ProfesoresController
│       ├── Middlewares/             # ManejadorExcepcionesGlobalMiddleware
│       ├── Extensiones/             # ExtensionesInyeccionDependencias
│       ├── Program.cs               # Pipeline, CORS, Swagger, Auto-Db & Seeding
│       └── appsettings.json         # Configuración de conexión SQL Server
│
└── tests/
    └── PruebaTecnicaInter.UnitTests/ # Pruebas unitarias en español con xUnit, Moq y FluentAssertions
```

---

## 🗄️ 2. Base de Datos y Entity Framework Core (SQL Server)

- **Proveedor**: `Microsoft.EntityFrameworkCore.SqlServer` (versión 8.0.8).
- **Estrategia Code-First**:
  - `Program.cs` invoca `InicializadorBaseDatos.InicializarAsync(context)` al arrancar.
  - Ejecuta `context.Database.EnsureCreatedAsync()` para verificar y crear automáticamente la base de datos y tablas si no existen.
  - **Seed Data Idempotente**: Si la base de datos está vacía, inserta automáticamente:
    * **5 Profesores**: Alan Turing, Ada Lovelace, Edsger Dijkstra, Margaret Hamilton y Donald Knuth.
    * **10 Materias (2 por cada profesor, 3 créditos cada una)**:
      1. *Estructuras de Datos y Algoritmos* (3 cr) - Alan Turing
      2. *Teoría de la Computación* (3 cr) - Alan Turing
      3. *Arquitectura de Software y Patrones* (3 cr) - Ada Lovelace
      4. *Programación Orientada a Objetos Avanzada* (3 cr) - Ada Lovelace
      5. *Sistemas Distribuidos y Redes* (3 cr) - Edsger Dijkstra
      6. *Algoritmos de Optimización y Grafos* (3 cr) - Edsger Dijkstra
      7. *Ingeniería de Software Crítico y Confiabilidad* (3 cr) - Margaret Hamilton
      8. *Metodologías Ágiles y DevOps* (3 cr) - Margaret Hamilton
      9. *Análisis de Complejidad y Algorítmica* (3 cr) - Donald Knuth
      10. *Compiladores y Lenguajes de Programación* (3 cr) - Donald Knuth
- **Cadena de Conexión Configurable** (`backend/src/Infrastructure.API/appsettings.json`):
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PruebaTecnicaDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true;"
  }
  ```

---

## 🐳 3. Despliegue con Docker y Docker Compose

La solución cuenta con contenedorización completa para levantar todo el ecosistema con un solo comando:

```bash
docker compose up --build
```

Esto inicia automáticamente:
1. **`sqlserver`** (Puerto `1433`): Contenedor oficial de Microsoft SQL Server 2022 con healthcheck.
2. **`backend`** (Puerto `5185`): API .NET 8 que espera a que SQL Server esté listo, crea las tablas y siembra los datos automáticamente.
3. **`frontend`** (Puerto `5173`): Servidor Nginx optimizado con la aplicación React compilada y proxy reverso hacia la API.

---

## 🚀 4. Ejecución Local (Sin Docker)

### Paso 1: Ejecutar el Backend (.NET 8 Web API)
```bash
cd backend/src/Infrastructure.API
dotnet run
```
- Swagger en: `http://localhost:5185/swagger`

### Paso 2: Ejecutar las Pruebas Unitarias
```bash
dotnet test backend/PruebaTecnicaInter.sln
```

### Paso 3: Ejecutar el Frontend (React con Vite)
```bash
cd frontend
npm run dev
```
- Aplicación en: `http://localhost:5173`

---

## 📡 5. Endpoints Principales de la API

| Método | Endpoint | Descripción |
|---|---|---|
| `GET` | `/api/estudiantes` | Obtiene todos los estudiantes y sus asignaturas inscritas |
| `GET` | `/api/estudiantes/{id}` | Obtiene el detalle de un estudiante por su ID |
| `POST` | `/api/estudiantes` | Registra un estudiante validando máx. 3 materias y profesores distintos |
| `PUT` | `/api/estudiantes/{id}` | Actualiza datos y materias del estudiante aplicando las reglas de negocio |
| `DELETE`| `/api/estudiantes/{id}` | Elimina un estudiante y sus inscripciones asociadas |
| `GET` | `/api/estudiantes/{id}/companeros` | **Obtiene únicamente los nombres de los compañeros por cada materia** |
| `GET` | `/api/materias` | Obtiene el catálogo de las 10 materias y sus docentes |
| `GET` | `/api/profesores` | Obtiene los 5 profesores y sus materias asignadas |


## Base de Datos (SQL Server 2022)

1. Ejecutar el script `database/create_database.sql` en SQL Server Management Studio (SSMS) o Azure Data Studio para crear la base de datos `PruebaTecnicaInterDb`.
2. Configurar la cadena de conexión en `backend/src/Infrastructure.API/appsettings.json`.
3. Al iniciar el backend por primera vez (`dotnet run`), **Entity Framework Core creará automáticamente las tablas** y ejecutará el sembrado de datos inicial (5 profesores y 10 materias de 3 créditos cada una).
