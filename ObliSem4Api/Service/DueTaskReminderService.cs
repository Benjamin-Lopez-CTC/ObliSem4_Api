using ObliSem4Api.Interfaces;

namespace ObliSem4Api.Service
{
    public class DueTaskReminderService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DueTaskReminderService> _logger;

        // Revisa cada 15 minutos
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(15);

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
                        var subject = $"Recordatorio: \"{task.Title}\" vence pronto";
                        var body =
                            $"Hola,\n\n" +
                            $"La tarea que marcaste con prioridad alta \"{task.Title}\" vence el {task.DueDate:dd/MM/yyyy HH:mm} (UTC). \n\n" +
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
