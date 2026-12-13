namespace ObliSem4Api.Interfaces
{
    public interface IFcmService
    {
        Task<bool> SendTaskReminderAsync(
            string fcmToken,
            int taskId,
            string title,
            string? description,
            string priority,
            DateTime? dueDateUtc,
            string type = "task_due");

        Task<bool> SendProjectReminderAsync(
            string fcmToken,
            int projectId,
            string name,
            string? description,
            DateOnly? endDate);
    }
}