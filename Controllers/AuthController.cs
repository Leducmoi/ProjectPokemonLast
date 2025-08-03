using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Create_database_for_Pokemon.Models;
using Create_database_for_Pokemon.Models.Auth;
using Create_database_for_Pokemon.Services;

namespace Create_database_for_Pokemon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IJwtService jwtService,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _logger = logger;
        }

        /// <summary>
        /// ??ng nh?p v?i email và password
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user == null || !user.IsActive)
                {
                    return BadRequest(new { message = "Email ho?c m?t kh?u không ?úng" });
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
                if (!result.Succeeded)
                {
                    return BadRequest(new { message = "Email ho?c m?t kh?u không ?úng" });
                }

                var roles = await _userManager.GetRolesAsync(user);
                var token = _jwtService.GenerateToken(user, roles);
                var refreshToken = _jwtService.GenerateRefreshToken();

                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                var response = new LoginResponse
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    ExpiryDate = DateTime.UtcNow.AddMinutes(60),
                    User = new UserResponse
                    {
                        Id = user.Id,
                        Email = user.Email!,
                        FullName = user.FullName,
                        Roles = roles,
                        IsActive = user.IsActive
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// ??ng ký tài kho?n DataEntry m?i (Admin only)
        /// </summary>
        [HttpPost("register")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<UserResponse>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "Email ?ã ???c s? d?ng" });
                }

                var user = new User
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FullName = request.FullName,
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedBy = User.Identity?.Name ?? "Admin"
                };

                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description);
                    return BadRequest(new { message = "Không th? t?o tài kho?n", errors });
                }

                await _userManager.AddToRoleAsync(user, UserRoles.DataEntry);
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
                _logger.LogError(ex, "Register error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// L?y thông tin profile
        /// </summary>
        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<UserResponse>> GetProfile()
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return BadRequest(new { message = "Token không h?p l?" });

                var user = await _userManager.FindByIdAsync(userId);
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
                _logger.LogError(ex, "Profile error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// ??ng xu?t
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return Ok(new { message = "??ng xu?t thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout error");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }
    }
}