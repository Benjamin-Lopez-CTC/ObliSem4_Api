using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ObliSem4Api.Models;

namespace ObliSem4Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Users> Users { get; set; }
    public DbSet<Projects> Projects { get; set; }
    public DbSet<Tasks> Tasks { get; set; }
    public DbSet<Subtasks> Subtasks { get; set; }

    // Etiqueta todos los DateTime leídos desde MySQL como UTC para serializar con sufijo "Z"
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>();
    }

    private sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(
                v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }

    private sealed class UtcNullableDateTimeConverter : ValueConverter<DateTime?, DateTime?>
    {
        public UtcNullableDateTimeConverter()
            : base(
                v => v.HasValue
                    ? (v.Value.Kind == DateTimeKind.Local ? v.Value.ToUniversalTime() : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc))
                    : null,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null)
        {
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relacion de Usuarios y Proyectos (1 a muchos)
        modelBuilder.Entity<Users>()
            .HasMany(u => u.Projects)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacion de Usuarios y Tareas (1 a muchos)
        modelBuilder.Entity<Users>()
            .HasMany(u => u.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacion de Proyectos y Tareas (1 a muchos)
        modelBuilder.Entity<Projects>()
            .HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relacion de Tareas y Subtareas (1 a muchos)
        modelBuilder.Entity<Tasks>()
            .HasMany(t => t.Subtasks)
            .WithOne(s => s.Task)
            .HasForeignKey(s => s.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indices unicos
        modelBuilder.Entity<Users>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Configuracion de valor por defecto para bloqueo de usuarios
        modelBuilder.Entity<Users>()
            .Property(u => u.IsBlocked)
            .HasDefaultValue(false);

        // Filtros globales para soft delete
        modelBuilder.Entity<Tasks>().HasQueryFilter(t => !t.IsDeleted);
        modelBuilder.Entity<Projects>().HasQueryFilter(p => !p.IsDeleted);

        // Filtro global para subtareas basado en la propiedad IsDeleted de la tarea asociada
        modelBuilder.Entity<Subtasks>().HasQueryFilter(s => !s.Task.IsDeleted);


        //Datos de prueba iniciales (fechas alineadas a la defensa del 16/12/2026)
        // USUARIOS (contraseñas: Usuario123 para usuario1 y usuario2; Admin1234 para admin1)
        modelBuilder.Entity<Users>().HasData(
            new Users
            {
                Id = 1,
                Email = "usuario1@email.com",
                PasswordHash = "AQAAAAIAAYagAAAAEDa0Tr2RGh8pMlT+pWyynjOM67cOFDDrCFb81914fwqDXyjjzm2mxCcAdzrFyppglA==",
                Role = "User",
                Theme = "light",
                IsBlocked = false,
                CreatedAt = new DateTime(2026, 11, 1, 12, 0, 0)
            },
            new Users
            {
                Id = 2,
                Email = "usuario2@email.com",
                PasswordHash = "AQAAAAIAAYagAAAAEMGBk2BNwWCoqfssZ0LtpGHRRhzX2eaPXFs4R0x/dBiVHCakBeaU19Shrc1D3tMlcg==",
                Role = "User",
                Theme = "dark",
                IsBlocked = false,
                CreatedAt = new DateTime(2026, 11, 5, 12, 0, 0)
            },
            new Users
            {
                Id = 3,
                Email = "admin1@email.com",
                PasswordHash = "AQAAAAIAAYagAAAAEL4cfJuv+haOT9QdNXmPl34/gDDQ0pJTUNZ+FYIw8AtXauoujp8ehwedy1GgSLyZ5g==",
                Role = "Admin",
                Theme = "light",
                IsBlocked = false,
                CreatedAt = new DateTime(2026, 11, 1, 10, 0, 0)
            }
        );

        // PROYECTOS
        modelBuilder.Entity<Projects>().HasData(
            new Projects
            {
                Id = 1,
                UserId = 1,
                Name = "App Memorias Mobile",
                Description = "Desarrollo del cliente móvil en Expo, pruebas de GPS y animaciones.",
                Status = "En progreso",
                StartDate = new DateOnly(2026, 11, 20),
                EndDate = new DateOnly(2026, 12, 30),
                AccentColor = "blue",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 11, 20, 12, 0, 0)
            },
            new Projects
            {
                Id = 2,
                UserId = 1,
                Name = "Entrega Facultad Semestre 4",
                Description = "Documentación técnica, diagramas y presentación final del obligatorio.",
                Status = "En progreso",
                StartDate = new DateOnly(2026, 11, 1),
                EndDate = new DateOnly(2026, 12, 14),
                AccentColor = "red",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 11, 1, 14, 0, 0)
            },
            new Projects
            {
                Id = 3,
                UserId = 1,
                Name = "Rediseño Web Blazor",
                Description = "Paridad visual y nuevas vistas de historial y administración en escritorio.",
                Status = "Pendiente",
                StartDate = new DateOnly(2026, 12, 20),
                EndDate = new DateOnly(2027, 1, 25),
                AccentColor = "orange",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 12, 8, 15, 0, 0)
            },
            new Projects
            {
                Id = 4,
                UserId = 1,
                Name = "Migración Base de Datos",
                Description = "Actualización de esquema MySQL, índices y bloqueo de usuarios.",
                Status = "Completado",
                StartDate = new DateOnly(2026, 10, 15),
                EndDate = new DateOnly(2026, 12, 10),
                AccentColor = "green",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 10, 15, 10, 0, 0)
            },
            new Projects
            {
                Id = 5,
                UserId = 2,
                Name = "Organización de eventos",
                Description = "Coordinación de eventos y reservas corporativas de fin de año.",
                Status = "En progreso",
                StartDate = new DateOnly(2026, 11, 1),
                EndDate = new DateOnly(2026, 12, 28),
                AccentColor = "purple",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 11, 1, 11, 0, 0)
            },
            new Projects
            {
                Id = 6,
                UserId = 2,
                Name = "Campaña de marketing",
                Description = "Diseño y ejecución de campaña digital en redes sociales.",
                Status = "Completado",
                StartDate = new DateOnly(2026, 9, 1),
                EndDate = new DateOnly(2026, 11, 30),
                AccentColor = "green",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 9, 1, 9, 0, 0)
            }
        );

        // TAREAS (sin AccentColor propio cuando pertenecen a un proyecto)
        modelBuilder.Entity<Tasks>().HasData(
            new Tasks
            {
                Id = 1,
                UserId = 1,
                ProjectId = 1,
                Title = "Presentar defensa del obligatorio",
                Description = "Demostración en vivo de API, Blazor Desktop y Expo Mobile.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 16, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 10, 12, 0, 0),
                ZoneLatitude = -34.9181,
                ZoneLongitude = -56.1665,
                ZoneRadiusMeters = 250,
                ZoneAddress = "Av. Julio Herrera y Reissig 565, Parque Rodó, Montevideo"
            },
            new Tasks
            {
                Id = 2,
                UserId = 1,
                ProjectId = 1,
                Title = "Verificar demo de notificaciones",
                Description = "Comprobar recordatorios de prioridad alta antes de la presentación.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 16, 16, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 12, 14, 0, 0)
            },
            new Tasks
            {
                Id = 3,
                UserId = 1,
                ProjectId = null,
                Title = "Probar vista de mapa sin dirección",
                Description = "Tarea con zona GPS sin texto de dirección para verificar el mapa en detalle.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 16, 20, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = "purple",
                CreatedAt = new DateTime(2026, 12, 13, 10, 0, 0),
                ZoneLatitude = -34.9011,
                ZoneLongitude = -56.1645,
                ZoneRadiusMeters = 500,
                ZoneAddress = null
            },
            new Tasks
            {
                Id = 4,
                UserId = 1,
                ProjectId = 2,
                Title = "Subir memoria técnica en PDF",
                Description = "Incluir arquitectura, DER y capturas de pantalla finales.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 14, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 5, 11, 0, 0)
            },
            new Tasks
            {
                Id = 5,
                UserId = 1,
                ProjectId = 2,
                Title = "Corregir diagrama de secuencia",
                Description = "Actualizar flujo de bloqueo de usuarios y validación de JWT.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 15, 15, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 7, 16, 0, 0)
            },
            new Tasks
            {
                Id = 6,
                UserId = 1,
                ProjectId = null,
                Title = "Devolver libro en biblioteca",
                Description = "Entregar ejemplar prestado en mostrador principal.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 13, 17, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = "orange",
                CreatedAt = new DateTime(2026, 12, 2, 13, 0, 0),
                ZoneLatitude = -34.9033,
                ZoneLongitude = -56.1769,
                ZoneRadiusMeters = 250,
                ZoneAddress = "Av. 18 de Julio 1790, Cordón, Montevideo"
            },
            new Tasks
            {
                Id = 7,
                UserId = 1,
                ProjectId = 1,
                Title = "Generar build APK final",
                Description = "Compilar APK de vista previa y probar instalación en dispositivo físico.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 18, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 11, 15, 0, 0)
            },
            new Tasks
            {
                Id = 8,
                UserId = 1,
                ProjectId = 3,
                Title = "Implementar historial en Blazor",
                Description = "Aplicar diseño de eje vertical izquierdo en la versión de escritorio.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 21, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 11, 18, 0, 0)
            },
            new Tasks
            {
                Id = 9,
                UserId = 1,
                ProjectId = null,
                Title = "Comprar insumos de oficina",
                Description = "Reponer cuadernos, marcadores y adaptadores USB.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 19, 16, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = "yellow",
                CreatedAt = new DateTime(2026, 12, 12, 11, 0, 0),
                ZoneLatitude = -34.9011,
                ZoneLongitude = -56.1645,
                ZoneRadiusMeters = 500,
                ZoneAddress = "Tres Cruces Shopping, Bv. Artigas 1825, Montevideo"
            },
            new Tasks
            {
                Id = 10,
                UserId = 1,
                ProjectId = 4,
                Title = "Aplicar migración de bloqueo",
                Description = "Agregar columna IsBlocked en Users y validar en cada request JWT.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 9, 18, 0, 0),
                CompletedAt = new DateTime(2026, 12, 8, 17, 0, 0),
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 4, 10, 0, 0)
            },
            new Tasks
            {
                Id = 11,
                UserId = 1,
                ProjectId = 4,
                Title = "Verificar claves foráneas e índices",
                Description = "Confirmar eliminación en cascada de subtareas y SetNull en proyectos.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 10, 18, 0, 0),
                CompletedAt = new DateTime(2026, 12, 10, 14, 30, 0),
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 6, 12, 0, 0)
            },
            new Tasks
            {
                Id = 12,
                UserId = 1,
                ProjectId = 1,
                Title = "Implementar vista de calendario",
                Description = "Mostrar grilla de lunes a domingo con indicadores de color por tarea.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 15, 18, 0, 0),
                CompletedAt = new DateTime(2026, 12, 14, 19, 0, 0),
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 9, 14, 0, 0)
            },
            new Tasks
            {
                Id = 13,
                UserId = 1,
                ProjectId = 1,
                Title = "Agregar panel de estadísticas Admin",
                Description = "Métricas globales de usuarios, tareas, proyectos y leaderboard.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 16, 12, 0, 0),
                CompletedAt = new DateTime(2026, 12, 15, 16, 30, 0),
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 10, 16, 0, 0)
            },
            new Tasks
            {
                Id = 14,
                UserId = 1,
                ProjectId = 2,
                Title = "Borrador antiguo de portada",
                Description = "Reemplazado por la versión final entregada.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 12, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = true,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 3, 15, 0, 0)
            },
            new Tasks
            {
                Id = 15,
                UserId = 2,
                ProjectId = 5,
                Title = "Reservar salón para evento",
                Description = "Contactar proveedores y confirmar reserva en el Centro.",
                Priority = "high",
                DueDate = new DateTime(2026, 12, 16, 19, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 5, 10, 0, 0),
                ZoneLatitude = -34.9055,
                ZoneLongitude = -56.1910,
                ZoneRadiusMeters = 200,
                ZoneAddress = "Centro, Montevideo, Uruguay"
            },
            new Tasks
            {
                Id = 16,
                UserId = 2,
                ProjectId = 5,
                Title = "Confirmar lista de invitados",
                Description = "Enviar invitaciones finales y registrar confirmaciones.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 20, 18, 0, 0),
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 12, 8, 12, 0, 0)
            },
            new Tasks
            {
                Id = 17,
                UserId = 2,
                ProjectId = 6,
                Title = "Diseñar publicaciones de campaña",
                Description = "Crear piezas gráficas para redes sociales.",
                Priority = "low",
                DueDate = new DateTime(2026, 11, 28, 18, 0, 0),
                CompletedAt = new DateTime(2026, 11, 27, 15, 0, 0),
                IsDeleted = false,
                DueEmailSent = true,
                AccentColor = null,
                CreatedAt = new DateTime(2026, 11, 10, 10, 0, 0)
            },
            new Tasks
            {
                Id = 18,
                UserId = 2,
                ProjectId = null,
                Title = "Enviar informe mensual",
                Description = "Preparar y enviar resumen de actividades del mes.",
                Priority = "low",
                DueDate = new DateTime(2026, 12, 15, 18, 0, 0),
                CompletedAt = new DateTime(2026, 12, 14, 11, 0, 0),
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = "blue",
                CreatedAt = new DateTime(2026, 12, 1, 9, 0, 0)
            }
        );

        // SUBTAREAS
        modelBuilder.Entity<Subtasks>().HasData(
            new Subtasks { Id = 1, TaskId = 1, Description = "Mostrar flujo de creación de tareas y subtareas", IsCompleted = true },
            new Subtasks { Id = 2, TaskId = 1, Description = "Demostrar check-in con zona geográfica", IsCompleted = false },
            new Subtasks { Id = 3, TaskId = 1, Description = "Revisar panel de administración y bloqueo", IsCompleted = false },
            new Subtasks { Id = 4, TaskId = 2, Description = "Probar canal de prioridad alta", IsCompleted = true },
            new Subtasks { Id = 5, TaskId = 2, Description = "Verificar recepción en segundo plano", IsCompleted = false },
            new Subtasks { Id = 6, TaskId = 4, Description = "Redactar introducción y alcance", IsCompleted = true },
            new Subtasks { Id = 7, TaskId = 4, Description = "Exportar versión final en PDF", IsCompleted = false },
            new Subtasks { Id = 8, TaskId = 7, Description = "Ajustar app.json para tráfico HTTP local", IsCompleted = false },
            new Subtasks { Id = 9, TaskId = 7, Description = "Instalar y validar en Android", IsCompleted = false },
            new Subtasks { Id = 10, TaskId = 13, Description = "Tarjetas KPI globales 2x2", IsCompleted = true },
            new Subtasks { Id = 11, TaskId = 13, Description = "Desglose de tareas y proyectos", IsCompleted = true },
            new Subtasks { Id = 12, TaskId = 13, Description = "Leaderboard de actividad por usuario", IsCompleted = true },
            new Subtasks { Id = 13, TaskId = 15, Description = "Contactar salones disponibles", IsCompleted = true },
            new Subtasks { Id = 14, TaskId = 15, Description = "Comparar presupuestos", IsCompleted = false }
        );
    }
}
