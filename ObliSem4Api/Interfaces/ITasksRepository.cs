using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
using ObliSem4Api.Models;

namespace ObliSem4Api.Interfaces
{
    public interface ITasksRepository
    {
        //Get all con filtros opcionales
        Task<PagedResult<TaskReadDto>> GetFilteredAsync(int userId, TaskFilterDto filter);

        //Crea una nueva tarea para el usuario actualmente en sesion.
        Task CreateAsync(Tasks tarea);

        // Obtiene todas las tareas con prioridad alta que estan por vencer
        Task<List<Tasks>> GetHighPriorityDueSoonAsync(DateTime nowUtc, DateTime limitUtc);

        // Marca el campo DueEmailSent como true para avisar que ya se envio el correo de alta prioridad
        Task MarkDueEmailSentAsync(int taskId);
    }
}
