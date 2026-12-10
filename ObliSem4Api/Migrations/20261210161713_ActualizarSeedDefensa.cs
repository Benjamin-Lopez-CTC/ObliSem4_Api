using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ObliSem4Api.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarSeedDefensa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "EndDate", "Name", "StartDate" },
                values: new object[] { new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), "Desarrollo del cliente móvil en Expo, pruebas de GPS y animaciones.", new DateOnly(2026, 12, 30), "App Memorias Mobile", new DateOnly(2026, 11, 20) });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status" },
                values: new object[] { "red", new DateTime(2026, 11, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), "Documentación técnica, diagramas y presentación final del obligatorio.", new DateOnly(2026, 12, 14), "Entrega Facultad Semestre 4", new DateOnly(2026, 11, 1), "En progreso" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status", "UserId" },
                values: new object[] { "orange", new DateTime(2026, 12, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), "Paridad visual y nuevas vistas de historial y administración en escritorio.", new DateOnly(2027, 1, 25), "Rediseño Web Blazor", new DateOnly(2026, 12, 20), "Pendiente", 1 });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status", "UserId" },
                values: new object[] { "green", new DateTime(2026, 10, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Actualización de esquema MySQL, índices y bloqueo de usuarios.", new DateOnly(2026, 12, 10), "Migración Base de Datos", new DateOnly(2026, 10, 15), "Completado", 1 });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "AccentColor", "CreatedAt", "Description", "EndDate", "IsDeleted", "Name", "StartDate", "Status", "UserId" },
                values: new object[,]
                {
                    { 5, "purple", new DateTime(2026, 11, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), "Coordinación de eventos y reservas corporativas de fin de año.", new DateOnly(2026, 12, 28), false, "Organización de eventos", new DateOnly(2026, 11, 1), "En progreso", 2 },
                    { 6, "green", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Diseño y ejecución de campaña digital en redes sociales.", new DateOnly(2026, 11, 30), false, "Campaña de marketing", new DateOnly(2026, 9, 1), "Completado", 2 }
                });

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Mostrar flujo de creación de tareas y subtareas");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Demostrar check-in con zona geográfica");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Revisar panel de administración y bloqueo");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Probar canal de prioridad alta");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Verificar recepción en segundo plano");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "TaskId" },
                values: new object[] { "Redactar introducción y alcance", 4 });

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "TaskId" },
                values: new object[] { "Exportar versión final en PDF", 4 });

            migrationBuilder.InsertData(
                table: "Subtasks",
                columns: new[] { "Id", "Description", "IsCompleted", "TaskId" },
                values: new object[,]
                {
                    { 8, "Ajustar app.json para tráfico HTTP local", false, 7 },
                    { 9, "Instalar y validar en Android", false, 7 }
                });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "DueEmailSent", "Title", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { null, new DateTime(2026, 12, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), "Demostración en vivo de API, Blazor Desktop y Expo Mobile.", new DateTime(2026, 12, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Presentar defensa del obligatorio", "Av. Julio Herrera y Reissig 565, Parque Rodó, Montevideo", -34.918100000000003, -56.166499999999999, 250 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "Title" },
                values: new object[] { null, new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), "Comprobar recordatorios de prioridad alta antes de la presentación.", new DateTime(2026, 12, 16, 16, 0, 0, 0, DateTimeKind.Unspecified), "Verificar demo de notificaciones" });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "ProjectId", "Title", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { "purple", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Unspecified), "Tarea con zona GPS sin texto de dirección para verificar el mapa en detalle.", new DateTime(2026, 12, 16, 20, 0, 0, 0, DateTimeKind.Unspecified), null, "Probar vista de mapa sin dirección", -34.9011, -56.164499999999997, 500 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "DueEmailSent", "ProjectId", "Title" },
                values: new object[] { null, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), "Incluir arquitectura, DER y capturas de pantalla finales.", new DateTime(2026, 12, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "Subir memoria técnica en PDF" });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AccentColor", "CompletedAt", "CreatedAt", "Description", "DueDate", "Priority", "ProjectId", "Title", "UserId" },
                values: new object[] { null, null, new DateTime(2026, 12, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), "Actualizar flujo de bloqueo de usuarios y validación de JWT.", new DateTime(2026, 12, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "high", 2, "Corregir diagrama de secuencia", 1 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "Priority", "ProjectId", "Title", "UserId", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { "orange", new DateTime(2026, 12, 2, 13, 0, 0, 0, DateTimeKind.Unspecified), "Entregar ejemplar prestado en mostrador principal.", new DateTime(2026, 12, 13, 17, 0, 0, 0, DateTimeKind.Unspecified), "low", null, "Devolver libro en biblioteca", 1, "Av. 18 de Julio 1790, Cordón, Montevideo", -34.903300000000002, -56.176900000000003, 250 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AccentColor", "CompletedAt", "CreatedAt", "Description", "DueDate", "DueEmailSent", "Priority", "ProjectId", "Title", "UserId" },
                values: new object[] { null, null, new DateTime(2026, 12, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), "Compilar APK de vista previa y probar instalación en dispositivo físico.", new DateTime(2026, 12, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), false, "high", 1, "Generar build APK final", 1 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "IsDeleted", "Priority", "ProjectId", "Title" },
                values: new object[] { null, new DateTime(2026, 12, 11, 18, 0, 0, 0, DateTimeKind.Unspecified), "Aplicar diseño de eje vertical izquierdo en la versión de escritorio.", new DateTime(2026, 12, 21, 18, 0, 0, 0, DateTimeKind.Unspecified), false, "low", 3, "Implementar historial en Blazor" });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AccentColor", "AttachmentKey", "AttachmentName", "AttachmentType", "AttachmentUrl", "CompletedAt", "CreatedAt", "Description", "DueDate", "DueEmailSent", "IsDeleted", "Priority", "ProjectId", "Title", "UserId", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[,]
                {
                    { 9, "yellow", null, null, null, null, null, new DateTime(2026, 12, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), "Reponer cuadernos, marcadores y adaptadores USB.", new DateTime(2026, 12, 19, 16, 0, 0, 0, DateTimeKind.Unspecified), false, false, "low", null, "Comprar insumos de oficina", 1, "Tres Cruces Shopping, Bv. Artigas 1825, Montevideo", -34.9011, -56.164499999999997, 500 },
                    { 10, null, null, null, null, null, new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), "Agregar columna IsBlocked en Users y validar en cada request JWT.", new DateTime(2026, 12, 9, 18, 0, 0, 0, DateTimeKind.Unspecified), true, false, "high", 4, "Aplicar migración de bloqueo", 1, null, null, null, null },
                    { 11, null, null, null, null, null, new DateTime(2026, 12, 10, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 12, 0, 0, 0, DateTimeKind.Unspecified), "Confirmar eliminación en cascada de subtareas y SetNull en proyectos.", new DateTime(2026, 12, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, "low", 4, "Verificar claves foráneas e índices", 1, null, null, null, null },
                    { 12, null, null, null, null, null, new DateTime(2026, 12, 14, 19, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 14, 0, 0, 0, DateTimeKind.Unspecified), "Mostrar grilla de lunes a domingo con indicadores de color por tarea.", new DateTime(2026, 12, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, "low", 1, "Implementar vista de calendario", 1, null, null, null, null },
                    { 13, null, null, null, null, null, new DateTime(2026, 12, 15, 16, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), "Métricas globales de usuarios, tareas, proyectos y leaderboard.", new DateTime(2026, 12, 16, 12, 0, 0, 0, DateTimeKind.Unspecified), true, false, "high", 1, "Agregar panel de estadísticas Admin", 1, null, null, null, null },
                    { 14, null, null, null, null, null, null, new DateTime(2026, 12, 3, 15, 0, 0, 0, DateTimeKind.Unspecified), "Reemplazado por la versión final entregada.", new DateTime(2026, 12, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), false, true, "low", 2, "Borrador antiguo de portada", 1, null, null, null, null },
                    { 18, "blue", null, null, null, null, new DateTime(2026, 12, 14, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Preparar y enviar resumen de actividades del mes.", new DateTime(2026, 12, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, "low", null, "Enviar informe mensual", 2, null, null, null, null }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), "usuario1@email.com", "AQAAAAIAAYagAAAAEDa0Tr2RGh8pMlT+pWyynjOM67cOFDDrCFb81914fwqDXyjjzm2mxCcAdzrFyppglA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Unspecified), "usuario2@email.com", "AQAAAAIAAYagAAAAEMGBk2BNwWCoqfssZ0LtpGHRRhzX2eaPXFs4R0x/dBiVHCakBeaU19Shrc1D3tMlcg==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "admin1@email.com", "AQAAAAIAAYagAAAAEL4cfJuv+haOT9QdNXmPl34/gDDQ0pJTUNZ+FYIw8AtXauoujp8ehwedy1GgSLyZ5g==" });

            migrationBuilder.InsertData(
                table: "Subtasks",
                columns: new[] { "Id", "Description", "IsCompleted", "TaskId" },
                values: new object[,]
                {
                    { 10, "Tarjetas KPI globales 2x2", true, 13 },
                    { 11, "Desglose de tareas y proyectos", true, 13 },
                    { 12, "Leaderboard de actividad por usuario", true, 13 }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AccentColor", "AttachmentKey", "AttachmentName", "AttachmentType", "AttachmentUrl", "CompletedAt", "CreatedAt", "Description", "DueDate", "DueEmailSent", "IsDeleted", "Priority", "ProjectId", "Title", "UserId", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[,]
                {
                    { 15, null, null, null, null, null, null, new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), "Contactar proveedores y confirmar reserva en el Centro.", new DateTime(2026, 12, 16, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, "high", 5, "Reservar salón para evento", 2, "Centro, Montevideo, Uruguay", -34.905500000000004, -56.191000000000003, 200 },
                    { 16, null, null, null, null, null, null, new DateTime(2026, 12, 8, 12, 0, 0, 0, DateTimeKind.Unspecified), "Enviar invitaciones finales y registrar confirmaciones.", new DateTime(2026, 12, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, "low", 5, "Confirmar lista de invitados", 2, null, null, null, null },
                    { 17, null, null, null, null, null, new DateTime(2026, 11, 27, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Crear piezas gráficas para redes sociales.", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), true, false, "low", 6, "Diseñar publicaciones de campaña", 2, null, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Subtasks",
                columns: new[] { "Id", "Description", "IsCompleted", "TaskId" },
                values: new object[,]
                {
                    { 13, "Contactar salones disponibles", true, 15 },
                    { 14, "Comparar presupuestos", false, 15 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "EndDate", "Name", "StartDate" },
                values: new object[] { new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Desarrollo de una plataforma web para gestionar tareas y proyectos.", new DateOnly(2026, 12, 20), "Desarrollo de aplicación web", new DateOnly(2026, 1, 15) });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status" },
                values: new object[] { "orange", new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Planificación y ejecución de reformas en la oficina principal.", new DateOnly(2027, 1, 15), "Reforma de oficina", new DateOnly(2026, 11, 20), "Pendiente" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status", "UserId" },
                values: new object[] { "green", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diseño y ejecución de una campaña de marketing digital.", new DateOnly(2026, 6, 30), "Campaña de marketing", new DateOnly(2026, 3, 1), "Completado", 2 });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "EndDate", "Name", "StartDate", "Status", "UserId" },
                values: new object[] { "purple", new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Organización de eventos corporativos durante el año.", new DateOnly(2026, 12, 15), "Organización de eventos", new DateOnly(2026, 8, 1), "En progreso", 2 });

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Diseñar pantalla de inicio");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Diseñar pantalla de proyectos");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Diseñar pantalla de tareas");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Crear endpoint de registro");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Crear endpoint de login");

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "TaskId" },
                values: new object[] { "Contactar salones disponibles", 6 });

            migrationBuilder.UpdateData(
                table: "Subtasks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "TaskId" },
                values: new object[] { "Comparar presupuestos", 6 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "DueEmailSent", "Title", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { "blue", new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Crear los diseños de las pantallas principales de la aplicación.", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Diseñar interfaz principal", "Montevideo, Uruguay", -34.9011, -56.164499999999997, 100 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "Title" },
                values: new object[] { "red", new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Implementar registro, inicio de sesión y cierre de sesión.", new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Implementar autenticación" });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "ProjectId", "Title", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { "green", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Documentar todos los endpoints de la API utilizando Swagger.", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Documentar API", null, null, null });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "DueEmailSent", "ProjectId", "Title" },
                values: new object[] { "orange", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comprar materiales necesarios para el trabajo.", new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, "Comprar materiales" });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AccentColor", "CompletedAt", "CreatedAt", "Description", "DueDate", "Priority", "ProjectId", "Title", "UserId" },
                values: new object[] { "purple", new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Crear las publicaciones para redes sociales.", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "low", 3, "Diseñar publicaciones", 2 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "Priority", "ProjectId", "Title", "UserId", "ZoneAddress", "ZoneLatitude", "ZoneLongitude", "ZoneRadiusMeters" },
                values: new object[] { "yellow", new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Contactar proveedores y reservar el salón para el evento.", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "high", 4, "Reservar salón", 2, "Centro, Montevideo, Uruguay", -34.905500000000004, -56.191000000000003, 200 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AccentColor", "CompletedAt", "CreatedAt", "Description", "DueDate", "DueEmailSent", "Priority", "ProjectId", "Title", "UserId" },
                values: new object[] { "blue", new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Preparar y enviar el informe mensual de actividades.", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "low", null, "Enviar informe mensual", 2 });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AccentColor", "CreatedAt", "Description", "DueDate", "IsDeleted", "Priority", "ProjectId", "Title" },
                values: new object[] { "orange", new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Analizar los costos estimados de la reforma.", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "high", 2, "Revisar presupuesto" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "juan@gmail.com", "HASH_PRUEBA_123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "maria@gmail.com", "HASH_PRUEBA_456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@gmail.com", "HASH_PRUEBA_789" });
        }
    }
}
