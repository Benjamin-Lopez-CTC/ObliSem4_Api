using Microsoft.EntityFrameworkCore;
using ObliSem4Api.Data;
using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
using ObliSem4Api.Interfaces;
using ObliSem4Api.Models;

namespace ObliSem4Api.Repository
{
    public class TasksRepository : ITasksRepository
    {
        private readonly AppDbContext _context;

        public TasksRepository(AppDbContext context)
        {
            _context = context;
        }

        // Obtiene todas las tareas del usuario actualmente en sesion, con filtros opcionales.
        public async Task<PagedResult<TaskReadDto>> GetFilteredAsync(int userId, TaskFilterDto filter)
        {
            IQueryable<Tasks> query = _context.Tasks
                .Where(t => t.UserId == userId)
                .AsNoTracking();

            query = ApplyFilters(query, filter, userId);

            //Cantidad de registros, paginacion y query final
            int total = await query.CountAsync();
            
            int salto = (filter.Page - 1) * filter.PageSize;

            var tasks = await query
                .Skip(salto)
                .Take(filter.PageSize)
                .Select(e => new TaskReadDto
                {
                    Id = e.Id,
                    IdProject = e.ProjectId,
                    Title = e.Title,
                    Description = e.Description,
                    Priority = e.Priority,
                    DueDate = e.DueDate,
                    CompletedAt = e.CompletedAt,
                    IsDeleted = e.IsDeleted,
                    DueEmailSent = e.DueEmailSent,
                    AccentColor = e.AccentColor,
                    CreatedAt = e.CreatedAt,
                    ZoneLatitude = e.ZoneLatitude,
                    ZoneLongitude = e.ZoneLongitude,
                    ZoneRadiusMeters = e.ZoneRadiusMeters,
                    ZoneAddress = e.ZoneAddress,
                    AttachmentKey = e.AttachmentKey,
                    AttachmentName = e.AttachmentName,
                    AttachmentType = e.AttachmentType,
                    AttachmentUrl = e.AttachmentUrl,
                    Subtasks = e.Subtasks != null
                        ? e.Subtasks.Select(s => new SubtaskReadDto
                        {
                            Id = s.Id,
                            Description = s.Description,
                            IsCompleted = s.IsCompleted
                        }).ToList()
                        : new List<SubtaskReadDto>()
                })
                .ToListAsync();

            return new PagedResult<TaskReadDto>
            {
                Items = tasks,
                Total = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<PagedResult<TaskAdminReadDto>> GetAllAdminAsync(TaskFilterDto filter)
        {
            IQueryable<Tasks> query = _context.Tasks
                .Include(t => t.User)
                .AsNoTracking();

            if (filter.UserId.HasValue)
            {
                query = query.Where(t => t.UserId == filter.UserId.Value);
            }

            query = ApplyFilters(query, filter, filter.UserId);

            int total = await query.CountAsync();
            
            int salto = (filter.Page - 1) * filter.PageSize;

            var tasks = await query
                .Skip(salto)
                .Take(filter.PageSize)
                .Select(e => new TaskAdminReadDto
                {
                    Id = e.Id,
                    IdProject = e.ProjectId,
                    Title = e.Title,
                    Description = e.Description,
                    Priority = e.Priority,
                    DueDate = e.DueDate,
                    CompletedAt = e.CompletedAt,
                    IsDeleted = e.IsDeleted,
                    DueEmailSent = e.DueEmailSent,
                    AccentColor = e.AccentColor,
                    CreatedAt = e.CreatedAt,
                    ZoneLatitude = e.ZoneLatitude,
                    ZoneLongitude = e.ZoneLongitude,
                    ZoneRadiusMeters = e.ZoneRadiusMeters,
                    ZoneAddress = e.ZoneAddress,
                    AttachmentKey = e.AttachmentKey,
                    AttachmentName = e.AttachmentName,
                    AttachmentType = e.AttachmentType,
                    AttachmentUrl = e.AttachmentUrl,
                    CreatorEmail = e.User.Email,
                    Subtasks = e.Subtasks != null
                        ? e.Subtasks.Select(s => new SubtaskReadDto
                        {
                            Id = s.Id,
                            Description = s.Description,
                            IsCompleted = s.IsCompleted
                        }).ToList()
                        : new List<SubtaskReadDto>()
                })
                .ToListAsync();

            return new PagedResult<TaskAdminReadDto>
            {
                Items = tasks,
                Total = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        // Metodo reutilizable para aplicar filtros, usado en el get comun y en el de admin
        private static IQueryable<Tasks> ApplyFilters(IQueryable<Tasks> query, TaskFilterDto filter, int? userId)
        {
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;
            if (filter.PageSize > 100) filter.PageSize = 100;
            if (filter.IsDeleted)
            {
                query = query.IgnoreQueryFilters().Where(e => e.IsDeleted);
                if (userId.HasValue) query = query.Where(e => e.UserId == userId.Value);
            }
            if (filter.ProjectId.HasValue)
                query = query.Where(e => e.ProjectId == filter.ProjectId.Value);
            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(e => e.Title.Contains(filter.Title));
            if (!string.IsNullOrWhiteSpace(filter.Description))
                query = query.Where(e => e.Description.Contains(filter.Description));
            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(e => e.Title.Contains(filter.Search) || e.Description.Contains(filter.Search));
            if (!string.IsNullOrWhiteSpace(filter.Priority))
                query = query.Where(e => e.Priority == filter.Priority);
            if (!string.IsNullOrWhiteSpace(filter.AccentColor))
                query = query.Where(e => e.AccentColor == filter.AccentColor);
            if (filter.DueDate.HasValue)
                query = query.Where(e => e.DueDate.HasValue && e.DueDate.Value.Date == filter.DueDate.Value.Date);
            if (filter.CompletedAt.HasValue)
                query = query.Where(e => e.CompletedAt.HasValue && e.CompletedAt.Value.Date == filter.CompletedAt.Value.Date);
            if (filter.CreatedAt.HasValue)
                query = query.Where(e => e.CreatedAt.Date == filter.CreatedAt.Value.Date);
            if (filter.HasSubtasks)
                query = query.Where(e => e.Subtasks!.Any());
            if (filter.HasLocation)
                query = query.Where(e => e.ZoneLatitude != null && e.ZoneLongitude != null);
            if (filter.HasAttachment)
                query = query.Where(e => e.AttachmentKey != null);

            query = (filter.SortBy?.ToLower(), filter.SortDesc) switch
            {
                ("name" or "title", true) => query.OrderByDescending(t => t.Title).ThenBy(t => t.Id),
                ("name" or "title", false) => query.OrderBy(t => t.Title).ThenBy(t => t.Id),
                ("priority", true) => query.OrderByDescending(t => t.Priority == "high" ? 1 : 0).ThenBy(t => t.Id),
                ("priority", false) => query.OrderBy(t => t.Priority == "high" ? 1 : 0).ThenBy(t => t.Id),
                ("enddate" or "duedate", true) => query.OrderByDescending(t => t.DueDate).ThenBy(t => t.Id),
                ("enddate" or "duedate", false) => query.OrderBy(t => t.DueDate).ThenBy(t => t.Id),
                ("createdat", true) => query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id),
                ("createdat", false) => query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id),
                ("completedat", true) => query.OrderByDescending(t => t.CompletedAt).ThenBy(t => t.Id),
                ("completedat", false) => query.OrderBy(t => t.CompletedAt).ThenBy(t => t.Id),
                _ => query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id)
            };

            return query;
        }

        public async Task<Tasks?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.Subtasks)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Tasks?> GetByIdIncludingDeletedAsync(int id)
        {
            return await _context.Tasks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<Tasks>> GetAllByUserIdAsync(int userId)
        {
            return await _context.Tasks
                .Where(t => t.UserId == userId)
                .Include(t => t.Subtasks)
                .AsNoTracking()
                .ToListAsync();
        }

        // Crea una nueva tarea para el usuario actualmente en sesion.
        public async Task CreateAsync(Tasks tarea)
        {
            await _context.Tasks.AddAsync(tarea);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CompleteAsync(int id, int userId)
        {
            var tarea = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (tarea == null) return false;

            if (tarea.CompletedAt != null)
            {
                tarea.CompletedAt = null;
            }
            else
            {
                tarea.CompletedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetAttachmentAsync(int id, int userId, string key, string name, string type, string url)
        {
            var tarea = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (tarea == null) return false;

            tarea.AttachmentKey = key;
            tarea.AttachmentName = name;
            tarea.AttachmentType = type;
            tarea.AttachmentUrl = url;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, int userId)
        {
            var tarea = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (tarea == null) return false;

            tarea.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreAsync(int id, int userId)
        {
            var tarea = await _context.Tasks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId && t.IsDeleted);

            if (tarea == null) return false;

            tarea.IsDeleted = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HardDeleteAsync(int id)
        {
            var tarea = await _context.Tasks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarea == null) return false;

            _context.Tasks.Remove(tarea);
            await _context.SaveChangesAsync();
            return true;
        }

        // Obtiene todas las tareas con prioridad alta que estan por vencer que no enviaron el correo
        public async Task<List<Tasks>> GetHighPriorityDueSoonAsync(DateTime nowUtc, DateTime limitUtc)
        {
            return await _context.Tasks
                .Include(t => t.User)
                .Where(t => t.Priority == "high"
                    && t.DueDate.HasValue
                    && t.DueDate.Value >= nowUtc
                    && t.DueDate.Value <= limitUtc
                    && t.CompletedAt == null
                    && !t.DueEmailSent)
                .ToListAsync();
        }

        // Marca una tarea como ya notificada por correo
        public async Task MarkDueEmailSentAsync(int taskId)
        {
            var tarea = await _context.Tasks.FindAsync(taskId);
            if (tarea == null) return;

            tarea.DueEmailSent = true;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ToggleSubtaskAsync(int taskId, int subtaskId, int userId)
        {
            var subtask = await _context.Subtasks
                .FirstOrDefaultAsync(s => s.Id == subtaskId
                    && s.TaskId == taskId
                    && s.Task.UserId == userId);

            if (subtask == null) return false;

            subtask.IsCompleted = !subtask.IsCompleted;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Tasks>> GetDueSoonForPushAsync(DateTime fromUtc, DateTime limitUtc)
        {
            return await _context.Tasks
                .Include(t => t.User)
                .Where(t => t.DueDate.HasValue
                    && t.DueDate.Value >= fromUtc
                    && t.DueDate.Value <= limitUtc
                    && t.CompletedAt == null
                    && !t.DuePushSent
                    && !string.IsNullOrEmpty(t.User.FcmToken))
                .ToListAsync();
        }

        public async Task MarkDuePushSentAsync(int taskId)
        {
            var tarea = await _context.Tasks.FindAsync(taskId);
            if (tarea == null) return;

            tarea.DuePushSent = true;
            await _context.SaveChangesAsync();
        }
    }
}