using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
using ObliSem4Api.Models;

namespace ObliSem4Api.Interfaces
{
    public interface ITasksRepository
    {
        Task<PagedResult<TaskReadDto>> GetFilteredAsync(int userId, TaskFilterDto filter);
        Task<PagedResult<TaskAdminReadDto>> GetAllAdminAsync(TaskFilterDto filter);
        Task<Tasks?> GetByIdAsync(int id);
        Task<Tasks?> GetByIdIncludingDeletedAsync(int id);
        Task<List<Tasks>> GetAllByUserIdAsync(int userId);
        Task CreateAsync(Tasks tarea);
        Task<bool> CompleteAsync(int id, int userId);
        Task<bool> SetAttachmentAsync(int id, int userId, string key, string name, string type, string url);
        Task<bool> SoftDeleteAsync(int id, int userId);
        Task<bool> RestoreAsync(int id, int userId);
        Task<bool> HardDeleteAsync(int id);
        Task<List<Tasks>> GetHighPriorityDueSoonAsync(DateTime nowUtc, DateTime limitUtc);
        Task MarkDueEmailSentAsync(int taskId);
        Task<bool> ToggleSubtaskAsync(int taskId, int subtaskId, int userId);
        Task<List<Tasks>> GetDueSoonForPushAsync(DateTime fromUtc, DateTime limitUtc);
        Task MarkDuePushSentAsync(int taskId);
    }
}
