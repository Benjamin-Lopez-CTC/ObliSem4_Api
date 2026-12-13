using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using ObliSem4Api.Interfaces;

namespace ObliSem4Api.Service
{
    public class FcmService : IFcmService
    {
        private readonly ILogger<FcmService> _logger;
        private readonly bool _isInitialized;

        public FcmService(IConfiguration config, ILogger<FcmService> logger)
        {
            _logger = logger;
            var credPath = config["Firebase:CredentialsPath"];

            if (FirebaseApp.DefaultInstance != null)
            {
                _isInitialized = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(credPath) || !File.Exists(credPath))
            {
                _logger.LogWarning("Firebase:CredentialsPath no configurado o archivo inexistente. Push deshabilitado.");
                _isInitialized = false;
                return;
            }

            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(credPath)
            });
            _isInitialized = true;
            _logger.LogInformation("FirebaseAdmin inicializado correctamente.");
        }

        public async Task<bool> SendTaskReminderAsync(
            string fcmToken,
            int taskId,
            string title,
            string? description,
            string priority,
            DateTime? dueDateUtc,
            string type = "task_due")
        {
            if (!_isInitialized || string.IsNullOrWhiteSpace(fcmToken))
                return false;

            var message = new Message
            {
                Token = fcmToken,
                Android = new AndroidConfig
                {
                    Priority = Priority.High
                },
                Data = new Dictionary<string, string>
                {
                    ["type"] = type,
                    ["taskId"] = taskId.ToString(),
                    ["title"] = title,
                    ["description"] = description ?? string.Empty,
                    ["priority"] = priority,
                    ["dueDate"] = dueDateUtc?.ToString("O") ?? string.Empty
                }
            };

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("FCM enviado para tarea {TaskId}: {Response}", taskId, response);
                return true;
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogError(ex, "Error FCM ({Code}) para tarea {TaskId}.", ex.MessagingErrorCode, taskId);
                return false;
            }
        }

        public async Task<bool> SendProjectReminderAsync(
            string fcmToken,
            int projectId,
            string name,
            string? description,
            DateOnly? endDate)
        {
            if (!_isInitialized || string.IsNullOrWhiteSpace(fcmToken))
                return false;

            var message = new Message
            {
                Token = fcmToken,
                Android = new AndroidConfig
                {
                    Priority = Priority.High
                },
                Data = new Dictionary<string, string>
                {
                    ["type"] = "project_due",
                    ["projectId"] = projectId.ToString(),
                    ["title"] = name,
                    ["description"] = description ?? string.Empty,
                    ["endDate"] = endDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                    ["priority"] = "low"
                }
            };

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("FCM enviado para proyecto {ProjectId}: {Response}", projectId, response);
                return true;
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogError(ex, "Error FCM ({Code}) para proyecto {ProjectId}.", ex.MessagingErrorCode, projectId);
                return false;
            }
        }
    }
}