using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ObliSem4Api.DTO;
using ObliSem4Api.DTO.Filters;
using ObliSem4Api.DTO.Tasks;
using ObliSem4Api.Interfaces;
using System.Security.Claims;

namespace ObliSem4Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITasksService _service;
        public TasksController(ITasksService service)
        {
            _service = service;
        }

        // Obtiene el id del usuario actualmente en sesion
        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Token invalido");
            }

            return userId;
        }

        // GET: api/tasks/admin (solo Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public async Task<ActionResult<PagedResult<TaskAdminReadDto>>> GetAllAdmin([FromQuery] TaskFilterDto filter)
        {
            try
            {
                var tareas = await _service.GetAllAdminAsync(filter);
                return Ok(tareas);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/tasks
        // Obtiene todas las tareas del usuario actualmente en sesion, con filtros opcionales.
        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskReadDto>>> GetAll([FromQuery] TaskFilterDto filter)
        {
            try
            {
                var userId = GetCurrentUserId();
                var tareas = await _service.GetFilteredAsync(userId, filter);
                return Ok(tareas);
            } 
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            } 
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            } 
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/tasks/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskReadDto>> GetById(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var tarea = await _service.GetByIdAsync(id, userId);
                return Ok(tarea);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/tasks
        // Crea una nueva tarea para el usuario actualmente en sesion.
        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create([FromBody] TaskCreateDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var createdTask = await _service.CreateAsync(userId, dto);
                return StatusCode(201, createdTask);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PATCH: api/tasks/{id}/complete
        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(
            int id,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] TaskZoneCompleteDto? dto = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.CompleteAsync(id, userId, dto);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/tasks/{id}/attachment (form-data, key: "file")
        [HttpPost("{id:int}/attachment")]
        public async Task<ActionResult<TaskReadDto>> UploadAttachment(int id, IFormFile file)
        {
            try
            {
                var userId = GetCurrentUserId();
                var updated = await _service.UploadAttachmentAsync(id, userId, file);
                return Ok(updated);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // DELETE: api/tasks/{id} (soft delete => papelera)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.SoftDeleteAsync(id, userId);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PATCH: api/tasks/{id}/restore (sacar de papelera)
        [HttpPatch("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.RestoreAsync(id, userId);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PATCH: api/tasks/{taskId}/subtasks/{subtaskId}/toggle
        [HttpPatch("{taskId:int}/subtasks/{subtaskId:int}/toggle")]
        public async Task<IActionResult> ToggleSubtask(int taskId, int subtaskId)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.ToggleSubtaskAsync(taskId, subtaskId, userId);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/dashboard
        [HttpGet("/api/dashboard")]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            try
            {
                var userId = GetCurrentUserId();
                var dashboard = await _service.GetDashboardAsync(userId);
                return Ok(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // DELETE: api/tasks/{id}/hard (borrado de la base de datos + borra archivo dde Cloudinary, solo admin)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}/hard")]
        public async Task<IActionResult> HardDelete(int id)
        {
            try
            {
                await _service.HardDeleteAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}