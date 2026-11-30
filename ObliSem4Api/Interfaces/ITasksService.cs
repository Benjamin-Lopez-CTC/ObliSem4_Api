using ObliSem4Api.DTO;
using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
namespace ObliSem4Api.Interfaces
{
    public interface ITasksService
    {
        Task<PagedResult<TaskReadDto>> GetFilteredAsync(int userId, TaskFilterDto filter);
        Task<PagedResult<TaskAdminReadDto>> GetAllAdminAsync(TaskFilterDto filter);
        Task<TaskReadDto> GetByIdAsync(int id, int userId);
        Task<DashboardDto> GetDashboardAsync(int userId);
        Task<TaskReadDto> CreateAsync(int userId, TaskCreateDto dto);
        Task CompleteAsync(int id, int userId, TaskZoneCompleteDto? dto);
        Task<TaskReadDto> UploadAttachmentAsync(int id, int userId, IFormFile file);
        Task SoftDeleteAsync(int id, int userId);
        Task RestoreAsync(int id, int userId);
        Task HardDeleteAsync(int id);
        Task ToggleSubtaskAsync(int taskId, int subtaskId, int userId);
    }
}