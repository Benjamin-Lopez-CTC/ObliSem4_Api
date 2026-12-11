using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ObliSem4Api.DTO.Users;
using ObliSem4Api.Interfaces;


namespace ObliSem4Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _service;
        private readonly IUsersRepository _repository;
        private readonly IFcmService _fcmService;

        public UsersController(
            IUsersService service,
            IUsersRepository repository,
            IFcmService fcmService)
        {
            _service = service;
            _repository = repository;
            _fcmService = fcmService;
        }

        // Obtiene el id del usuario actualmente en sesion
        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (!int.TryParse(idClaim, out var userId))
            {
                throw new UnauthorizedAccessException(
                    "Token invalido");
            }

            return userId;
        }

        // Solo los administradores pueden obtener la lista de todos los usuarios registrados
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<List<UserReadDto>>> GetAll()
        {
            try
            {
                var users = await _service.GetAllAsync();
                return Ok(users);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // Metodo de registro de usuario
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] UserRegisterDto dto)
        {
            try
            {
                var res = await _service.RegisterAsync(dto);
                return StatusCode(201, res);
            } catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            } catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            } catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // Metodo de login de usuario
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] UserLoginDto dto)
        {
            try
            {
                var res = await _service.LoginAsync(dto);
                return Ok(res);
            } catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            } catch (InvalidOperationException ex)
            {
                return StatusCode(403, ex.Message);
            } catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            } 
        }

        // Devuelve el usuario actualmente en sesion
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserReadDto>> GetMe()
        {
            try
            {
                var userId = GetCurrentUserId();
                var user = await _service.GetByIdAsync(userId);
                return Ok(user);
            } catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            } catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            } catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // Actualiza el tema del usuario en sesion
        [Authorize]
        [HttpPatch("theme")]
        public async Task<IActionResult> UpdateTheme([FromBody] UserThemeDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.UpdateThemeAsync(userId, dto);
                return NoContent();
            } catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            } catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            } catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            } catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // Bloquea o desbloquea el acceso de un usuario (solo administradores)
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/block")]
        public async Task<IActionResult> UpdateBlocked(int id, [FromBody] UserBlockDto dto)
        {
            try
            {
                var currentAdminId = GetCurrentUserId();
                await _service.UpdateBlockedAsync(id, currentAdminId, dto);
                return NoContent();
            } catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            } catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            } catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            } catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // Registra o limpia el token FCM del dispositivo del usuario en sesion
        [Authorize]
        [HttpPatch("fcm-token")]
        public async Task<IActionResult> UpdateFcmToken([FromBody] UserFcmTokenDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _service.UpdateFcmTokenAsync(userId, dto);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (Exception) { return StatusCode(500, "Error interno del servidor"); }
        }

        // Endpoint de prueba para disparar una notificacion push inmediata al dispositivo actual
        [Authorize]
        [HttpPost("test-push")]
        public async Task<IActionResult> SendTestPush([FromQuery] string priority = "high")
        {
            var userId = GetCurrentUserId();
            var user = await _repository.GetByIdAsync(userId);
            if (user == null) return NotFound("Usuario no encontrado.");
            if (string.IsNullOrWhiteSpace(user.FcmToken))
                return BadRequest("Este usuario no tiene un token FCM registrado.");

            var ok = await _fcmService.SendTaskReminderAsync(
                user.FcmToken,
                0,
                priority == "high" ? "Prueba de alerta prioritaria" : "Prueba de recordatorio",
                "Notificación enviada desde ObliSem4Api vía Firebase + Notifee.",
                priority == "high" ? "high" : "low",
                DateTime.UtcNow.AddMinutes(10),
                "test_push");

            return ok ? Ok("Push enviado.") : StatusCode(500, "No se pudo enviar el push.");
        }
    }
}
