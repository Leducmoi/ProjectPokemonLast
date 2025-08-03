using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Create_database_for_Pokemon.Models;
using Create_database_for_Pokemon.Models.Auth;

namespace Create_database_for_Pokemon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserController> _logger;

        public UserController(UserManager<User> userManager, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// L?y danh sách t?t c? users (Admin only)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var users = _userManager.Users
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var userResponses = new List<UserResponse>();

                foreach (var user in users)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    userResponses.Add(new UserResponse
                    {
                        Id = user.Id,
                        Email = user.Email!,
                        FullName = user.FullName,
                        Roles = roles,
                        IsActive = user.IsActive
                    });
                }

                return Ok(userResponses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get users error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// L?y thông tin user theo ID (Admin only)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponse>> GetUserById(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "Ng??i dùng không t?n t?i" });

                var roles = await _userManager.GetRolesAsync(user);
                var response = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email!,
                    FullName = user.FullName,
                    Roles = roles,
                    IsActive = user.IsActive
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get user error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// Khóa/M? khóa tài kho?n user (Admin only)
        /// </summary>
        [HttpPut("{id}/toggle-active")]
        public async Task<ActionResult<UserResponse>> ToggleUserActive(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "Ng??i dùng không t?n t?i" });

                var currentUserId = User.FindFirst("userId")?.Value;
                if (user.Id == currentUserId)
                    return BadRequest(new { message = "Không th? khóa chính tài kho?n c?a mình" });

                user.IsActive = !user.IsActive;
                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description);
                    return BadRequest(new { message = "Không th? c?p nh?t tr?ng thái tài kho?n", errors });
                }

                var roles = await _userManager.GetRolesAsync(user);
                var response = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email!,
                    FullName = user.FullName,
                    Roles = roles,
                    IsActive = user.IsActive
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toggle user error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }
    }
}