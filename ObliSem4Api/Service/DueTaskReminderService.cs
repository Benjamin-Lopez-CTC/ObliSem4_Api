using ObliSem4Api.Interfaces;

namespace ObliSem4Api.Service
{
    public class DueTaskReminderService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DueTaskReminderService> _logger;

        // Revisa cada 1 minuto
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(1);

        private static readonly TimeZoneInfo UruguayTimeZone = ResolveUruguayTimeZone();

        private static TimeZoneInfo ResolveUruguayTimeZone()
        {
            foreach (var id in new[] { "America/Montevideo", "Montevideo Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.CreateCustomTimeZone("Uruguay", TimeSpan.FromHours(-3), "Uruguay (UTC-3)", "Uruguay Standard Time");
        }

        public DueTaskReminderService(IServiceScopeFactory scopeFactory, ILogger<DueTaskReminderService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        // Ejecuta el enviado de correo siempre y cuando no se solicite que pare, verifica si se solicita el parado cada 15 minutos segun el CheckInterval
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(CheckInterval);

            // Ejecuta una vez al iniciar y luego cada CheckInterval
            do
            {
                await CheckAndSendReminderAsync(stoppingToken);
            }
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken));
        }

        // Llena los datos del correo a enviar y registra el resultado en un logger
        private async Task CheckAndSendReminderAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var tasksRepo = scope.ServiceProvider.GetRequiredService<ITasksRepository>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                var now = DateTime.UtcNow;
                var limit = now.AddDays(2);

                var dueTasks = await tasksRepo.GetHighPriorityDueSoonAsync(now, limit);

                foreach (var task in dueTasks)
                {
                    if (stoppingToken.IsCancellationRequested) break;

                    try
                    {
                        var dueUtc = DateTime.SpecifyKind(task.DueDate!.Value, DateTimeKind.Utc);
                        var dueLocal = TimeZoneInfo.ConvertTimeFromUtc(dueUtc, UruguayTimeZone);

                        var subject = $"Recordatorio: \"{task.Title}\" vence pronto";
                        var body =
                            $"Hola,\n\n" +
                            $"La tarea que marcaste con prioridad alta \"{task.Title}\" vence el {dueLocal:dd/MM/yyyy HH:mm} (UTC-3).\n\n" +
                            $"Descripción: {(string.IsNullOrWhiteSpace(task.Description) ? "Sin descripción" : task.Description)}\n\n" +
                            $"No olvides completarla a tiempo.";

                        await emailService.SendEmailAsync(task.User.Email, subject, body);
                        await tasksRepo.MarkDueEmailSentAsync(task.Id);

                        _logger.LogInformation("Recordatorio enviado a {Email} por la tarea {TaskId}.", task.User.Email, task.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error enviando recordatorio para la tarea {TaskId}.", task.Id);
                    }
                }

                var fcmService = scope.ServiceProvider.GetRequiredService<IFcmService>();
                var pushTasks = await tasksRepo.GetDueSoonForPushAsync(now.AddMinutes(-5), now.AddMinutes(15));

                foreach (var task in pushTasks)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    if (string.IsNullOrWhiteSpace(task.User.FcmToken)) continue;

                    var sent = await fcmService.SendTaskReminderAsync(
                        task.User.FcmToken,
                        task.Id,
                        task.Title,
                        task.Description,
                        task.Priority,
                        task.DueDate);

                    if (sent)
                    {
                        await tasksRepo.MarkDuePushSentAsync(task.Id);
                    }
                }

                // Aviso push inmediato (<24h: hoy o mañana) para proyectos activos con fecha de fin cercana
                var projectsRepo = scope.ServiceProvider.GetRequiredService<IProjectsRepository>();
                var todayLocal = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, UruguayTimeZone));
                var dueProjects = await projectsRepo.GetDueSoonForPushAsync(todayLocal, todayLocal.AddDays(1));

                foreach (var project in dueProjects)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    if (string.IsNullOrWhiteSpace(project.User.FcmToken)) continue;

                    var sent = await fcmService.SendProjectReminderAsync(
                        project.User.FcmToken,
                        project.Id,
                        project.Name,
                        project.Description,
                        project.EndDate);

                    if (sent)
                    {
                        await projectsRepo.MarkDuePushSentAsync(project.Id);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Dejar vacio
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al verificar tareas por vencer.");
            }
        }
    }
}
