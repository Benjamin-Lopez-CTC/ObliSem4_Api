using Microsoft.AspNetCore.Http;
using ObliSem4Api.DTO;
using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
using ObliSem4Api.Interfaces;
using ObliSem4Api.Models;

namespace ObliSem4Api.Service
{
    public class TasksService : ITasksService
    {
        private readonly ITasksRepository _repository;
        private readonly IProjectsRepository _projectsRepository;
        private readonly ICloudinaryService _cloudinary;

        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public TasksService(ITasksRepository repository, IProjectsRepository projectsRepository, ICloudinaryService cloudinary)
        {
            _repository = repository;
            _projectsRepository = projectsRepository;
            _cloudinary = cloudinary;
        }

        // Convierte el objeto tarea al dto de lectura para omitir informacion innecesaria.
        private static TaskReadDto ToReadDto(Tasks task)
        {
            return new TaskReadDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt,
                IsDeleted = task.IsDeleted,
                DueEmailSent = task.DueEmailSent,
                AccentColor = task.AccentColor,
                CreatedAt = task.CreatedAt,
                IdProject = task.ProjectId,
                ZoneLatitude = task.ZoneLatitude,
                ZoneLongitude = task.ZoneLongitude,
                ZoneRadiusMeters = task.ZoneRadiusMeters,
                ZoneAddress = task.ZoneAddress,
                AttachmentKey = task.AttachmentKey,
                AttachmentName = task.AttachmentName,
                AttachmentType = task.AttachmentType,
                AttachmentUrl = task.AttachmentUrl,
                Subtasks = task.Subtasks?.Select(s => new SubtaskReadDto
                {
                    Id = s.Id,
                    Description = s.Description,
                    IsCompleted = s.IsCompleted
                }).ToList() ?? new List<SubtaskReadDto>()
            };
        }

        // Convierte el dto de creacion de tarea al modelo de tarea.
        private static Tasks ToModel(TaskCreateDto dto, int userId)
        {
            var task = new Tasks
            {
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description ?? string.Empty,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                CompletedAt = null,
                IsDeleted = false,
                DueEmailSent = false,
                AccentColor = dto.ProjectId.HasValue ? null : dto.AccentColor,
                CreatedAt = DateTime.UtcNow,
                ProjectId = dto.ProjectId,
                ZoneLatitude = dto.ZoneLatitude,
                ZoneLongitude = dto.ZoneLongitude,
                ZoneRadiusMeters = dto.ZoneRadiusMeters,
                ZoneAddress = dto.ZoneAddress?.Trim()
            };

            if (dto.Subtasks != null && dto.Subtasks.Count > 0)
            {
                task.Subtasks = dto.Subtasks
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => new Subtasks
                    {
                        Description = s.Trim(),
                        IsCompleted = false
                    })
                    .ToList();
            }

            return task;
        }

        // Obtiene todas las tareas del usuario actualmente en sesion, con filtros opcionales.
        public async Task<PagedResult<TaskReadDto>> GetFilteredAsync(int userId, TaskFilterDto filter)
        {
            NormalizeAndValidateFilter(filter);
            return await _repository.GetFilteredAsync(userId, filter);
        }

        // Obtiene todas las tareas de todos los usuarios, solo para admin, filtros opcionales
        public async Task<PagedResult<TaskAdminReadDto>> GetAllAdminAsync(TaskFilterDto filter)
        {
            NormalizeAndValidateFilter(filter);
            return await _repository.GetAllAdminAsync(filter);
        }

        public async Task<TaskReadDto> GetByIdAsync(int id, int userId)
        {
            ValidarId(id);

            var task = await _repository.GetByIdAsync(id);
            if (task == null || task.UserId != userId)
            {
                throw new KeyNotFoundException($"No se encontro la tarea con ID {id}.");
            }

            return ToReadDto(task);
        }

        // Crea una nueva tarea para el usuario actualmente en sesion.
        public async Task<TaskReadDto> CreateAsync(int userId, TaskCreateDto dto)
        {
            dto.Title = dto.Title.Trim();
            dto.Description = dto.Description?.Trim();
            dto.Priority = dto.Priority.Trim().ToLower();
            dto.AccentColor = dto.AccentColor?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("El titulo es obligatorio.");
            }

            if (dto.DueDate.HasValue && dto.DueDate.Value.Date < DateTime.UtcNow.Date.AddDays(-1))
            {
                throw new ArgumentException("La fecha de vencimiento no puede estar en el pasado.");
            }

            ValidarDatos(dto.Title, dto.Description, dto.Priority, dto.DueDate, null, dto.AccentColor, null);
            ValidarZona(dto.ZoneLatitude, dto.ZoneLongitude, dto.ZoneRadiusMeters);

            if (dto.ProjectId.HasValue)
            {
                var project = await _projectsRepository.GetByIdAsync(dto.ProjectId.Value);
                if (project == null || project.UserId != userId)
                {
                    throw new KeyNotFoundException($"No se encontro el proyecto con ID {dto.ProjectId.Value}.");
                }
            }

            var tarea = ToModel(dto, userId);
            await _repository.CreateAsync(tarea);
            return ToReadDto(tarea);
        }

        public async Task CompleteAsync(int id, int userId, TaskZoneCompleteDto? dto)
        {
            ValidarId(id);

            var task = await _repository.GetByIdAsync(id);
            if (task == null || task.UserId != userId)
            {
                throw new KeyNotFoundException($"No se encontro la tarea con ID {id}.");
            }

            //if (task.CompletedAt != null) return;

            if (task.CompletedAt == null)
            {
                // Si la tarea tiene zona geografica, validar que el usuario este en el rango
                if (task.ZoneLatitude.HasValue && task.ZoneLongitude.HasValue && task.ZoneRadiusMeters.HasValue)
                {
                    if (dto == null || !dto.ZoneLatitude.HasValue || !dto.ZoneLongitude.HasValue)
                    {
                        throw new ArgumentException("Esta tarea requiere enviar tu ubicacion actual para completarla.");
                    }

                    var distancia = CalculateDistanceMeters(
                        dto.ZoneLatitude.Value,
                        dto.ZoneLongitude.Value,
                        task.ZoneLatitude.Value,
                        task.ZoneLongitude.Value
                    );

                    if (distancia > task.ZoneRadiusMeters.Value)
                    {
                        throw new InvalidOperationException(
                            $"Debes estar dentro de la zona ({task.ZoneRadiusMeters.Value} m) para completar esta tarea.");
                    }
                }
            }
            await _repository.CompleteAsync(id, userId);
        }

        public async Task<TaskReadDto> UploadAttachmentAsync(int id, int userId, IFormFile file)
        {
            ValidarId(id);

            if (file == null || file.Length == 0)
                throw new ArgumentException("Debe enviar un archivo valido.");

            if (file.Length > MaxFileSizeBytes)
                throw new ArgumentException("El archivo no puede superar los 10 MB.");

            var task = await _repository.GetByIdAsync(id);
            if (task == null || task.UserId != userId)
            {
                throw new KeyNotFoundException($"No se encontro la tarea con ID {id}.");
            }

            if (!string.IsNullOrEmpty(task.AttachmentKey))
            {
                throw new InvalidOperationException("Esta tarea ya tiene un archivo adjunto y no se puede modificar.");
            }

            var (publicId, url) = await _cloudinary.UploadFileAsync(file);

            await _repository.SetAttachmentAsync(
                id,
                userId,
                publicId,
                file.FileName,
                file.ContentType,
                url);

            task.AttachmentKey = publicId;
            task.AttachmentName = file.FileName;
            task.AttachmentType = file.ContentType;
            task.AttachmentUrl = url;

            return ToReadDto(task);
        }

        public async Task SoftDeleteAsync(int id, int userId)
        {
            ValidarId(id);
            var ok = await _repository.SoftDeleteAsync(id, userId);
            if (!ok) throw new KeyNotFoundException($"No se encontró la tarea con ID {id}.");
        }

        public async Task RestoreAsync(int id, int userId)
        {
            ValidarId(id);
            var ok = await _repository.RestoreAsync(id, userId);
            if (!ok) throw new KeyNotFoundException($"No se encontró la tarea con ID {id}.");
        }

        public async Task HardDeleteAsync(int id)
        {
            ValidarId(id);

            var task = await _repository.GetByIdIncludingDeletedAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"No se encontro la tarea con ID {id}.");

            var attachmentKey = task.AttachmentKey;
            await _repository.HardDeleteAsync(id);

            if (!string.IsNullOrEmpty(attachmentKey))
            {
                await _cloudinary.DeleteFileAsync(attachmentKey);
            }
        }

        public async Task ToggleSubtaskAsync(int taskId, int subtaskId, int userId)
        {
            ValidarId(taskId);
            if (subtaskId <= 0)
                throw new ArgumentException("El ID de la subtarea es obligatorio.");

            var ok = await _repository.ToggleSubtaskAsync(taskId, subtaskId, userId);
            if (!ok)
                throw new KeyNotFoundException($"No se encontro la subtarea con ID {subtaskId} en la tarea {taskId}.");
        }

        public async Task<DashboardDto> GetDashboardAsync(int userId)
        {
            var tasks = await _repository.GetAllByUserIdAsync(userId);
            var todayStart = DateTime.UtcNow.Date;
            var tomorrowStart = todayStart.AddDays(1);
            var upcomingEnd = todayStart.AddDays(8); // Próximos 7 días
            var today = tasks
                .Where(t => t.CompletedAt == null && t.DueDate.HasValue && t.DueDate.Value >= todayStart && t.DueDate.Value < tomorrowStart)
                .OrderBy(t => t.DueDate)
                .Select(ToReadDto)
                .ToList();
            var upcoming = tasks
                .Where(t => t.CompletedAt == null && t.DueDate.HasValue && t.DueDate.Value >= tomorrowStart && t.DueDate.Value < upcomingEnd)
                .OrderBy(t => t.DueDate)
                .Select(ToReadDto)
                .ToList();
            var overdue = tasks
                .Where(t => t.CompletedAt == null && t.DueDate.HasValue && t.DueDate.Value < todayStart)
                .OrderBy(t => t.DueDate)
                .Select(ToReadDto)
                .ToList();
            var completedTasks = tasks.Where(t => t.CompletedAt != null).ToList();
            var completedWithDueDate = completedTasks.Where(t => t.DueDate.HasValue).ToList();
            var onTimeCount = completedWithDueDate.Count(t => t.CompletedAt!.Value <= t.DueDate!.Value);
            return new DashboardDto
            {
                Today = today,
                TodayCount = today.Count,
                Upcoming = upcoming,
                UpcomingCount = upcoming.Count,
                Overdue = overdue,
                OverdueCount = overdue.Count,
                Stats = new DashboardStatsDto
                {
                    Completed = completedTasks.Count,
                    Pending = tasks.Count(t => t.CompletedAt == null),
                    Overdue = overdue.Count,
                    OnTimePercent = completedWithDueDate.Count == 0
                        ? 0
                        : onTimeCount * 100 / completedWithDueDate.Count
                }
            };
        }

        private static void NormalizeAndValidateFilter(TaskFilterDto filter)
        {
            filter.Title = filter.Title?.Trim();
            filter.Description = filter.Description?.Trim();
            filter.Priority = filter.Priority?.Trim().ToLower();
            filter.AccentColor = filter.AccentColor?.Trim().ToLower();
            ValidarDatos(
                filter.Title,
                filter.Description,
                filter.Priority,
                filter.DueDate,
                filter.CompletedAt,
                filter.AccentColor,
                filter.CreatedAt);
        }

        private static void ValidarId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la tarea es obligatorio.");
        }

        private static void ValidarZona(double? lat, double? lng, int? radius)
        {
            bool anySet = lat.HasValue || lng.HasValue || radius.HasValue;
            if (!anySet) return;

            if (!lat.HasValue || !lng.HasValue || !radius.HasValue)
                throw new ArgumentException("Si se define una zona, latitud, longitud y radio son obligatorios.");

            if (lat < -90 || lat > 90)
                throw new ArgumentException("La latitud debe estar entre -90 y 90.");

            if (lng < -180 || lng > 180)
                throw new ArgumentException("La longitud debe estar entre -180 y 180.");

            if (radius <= 0)
                throw new ArgumentException("El radio de la zone debe ser mayor a 0 metros.");
        }

        // Formula de Haversine: distancia en metros entre dos coordenadas GPS
        private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000; // Radio de la tierra en metros
            var dLat = (lat2 - lat1) * Math.PI / 180.0;
            var dLon = (lon2 - lon1) * Math.PI / 180.0;

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180)
                * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        //Metodo para validaciones.
        private static void ValidarDatos(
            string? title,
            string? description,
            string? priority,
            DateTime? dueDate,
            DateTime? completedAt,
            string? accentColor,
            DateTime? createdAt)
        {
            if (title?.Length > 100)
                throw new ArgumentException("El título no puede superar los 100 caracteres.");
            if (description?.Length > 500)
                throw new ArgumentException("La descripción no puede superar los 500 caracteres.");
            var prioridades = new[] { "low", "high" };
            if (!string.IsNullOrEmpty(priority) && !prioridades.Contains(priority.ToLower()))
                throw new ArgumentException("La prioridad no es válida.");
            var coloresValidos = new[] { "red", "blue", "green", "yellow", "purple", "orange" };
            if (!string.IsNullOrEmpty(accentColor) && !coloresValidos.Contains(accentColor.ToLower()))
                throw new ArgumentException("El color de acento no es válido.");
            if (dueDate.HasValue && createdAt.HasValue && dueDate < createdAt)
                throw new ArgumentException("La fecha de vencimiento no puede ser anterior a la fecha de creación.");
            if (completedAt.HasValue && createdAt.HasValue && completedAt < createdAt)
                throw new ArgumentException("La fecha de finalización no puede ser anterior a la fecha de creación.");
            if (createdAt.HasValue && createdAt > DateTime.UtcNow)
                throw new ArgumentException("La fecha de creación no puede ser posterior a la fecha actual.");
        }

    }
}
