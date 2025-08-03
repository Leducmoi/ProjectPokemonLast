using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Create_database_for_Pokemon.Data;
using Create_database_for_Pokemon.Models;

namespace Create_database_for_Pokemon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TypeController : ControllerBase
    {
        private readonly PokemonDbContext _context;
        private readonly ILogger<TypeController> _logger;

        public TypeController(PokemonDbContext context, ILogger<TypeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Lấy danh sách tất cả Pokemon Types
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<TypeDto>>> GetAllTypes()
        {
            try
            {
                var types = await _context.PokemonTypes
                    .OrderBy(t => t.Name)
                    .ToListAsync();

                var typeDtos = types.Select(t => new TypeDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    ColorCode = t.ColorCode,
                    IconUrl = t.IconUrl
                }).ToList();

                return Ok(typeDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting types");
                return StatusCode(500, new { message = "Có lỗi xảy ra" });
            }
        }

        /// <summary>
        /// Lấy thông tin type theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TypeDto>> GetTypeById(int id)
        {
            try
            {
                var type = await _context.PokemonTypes.FindAsync(id);
                if (type == null)
                    return NotFound(new { message = "Type không tồn tại" });

                var typeDto = new TypeDto
                {
                    Id = type.Id,
                    Name = type.Name,
                    ColorCode = type.ColorCode,
                    IconUrl = type.IconUrl
                };

                return Ok(typeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting type {TypeId}", id);
                return StatusCode(500, new { message = "Có lỗi xảy ra" });
            }
        }

        /// <summary>
        /// Lấy bảng hiệu quả type (Type effectiveness chart)
        /// </summary>
        [HttpGet("effectiveness")]
        public async Task<ActionResult<List<TypeEffectivenessDto>>> GetTypeEffectiveness()
        {
            try
            {
                var weaknesses = await _context.TypeWeaknesses
                    .Include(tw => tw.AttackingType)
                    .Include(tw => tw.DefendingType)
                    .ToListAsync();

                var effectiveness = weaknesses.Select(tw => new TypeEffectivenessDto
                {
                    AttackingType = tw.AttackingType.Name,
                    DefendingType = tw.DefendingType.Name,
                    Multiplier = tw.Multiplier
                }).ToList();

                return Ok(effectiveness);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting type effectiveness");
                return StatusCode(500, new { message = "Có lỗi xảy ra" });
            }
        }

        /// <summary>
        /// Tính hiệu quả của attacking type vs defending type
        /// </summary>
        [HttpGet("effectiveness/{attackingTypeId}/vs/{defendingTypeId}")]
        public async Task<ActionResult<decimal>> GetEffectiveness(int attackingTypeId, int defendingTypeId)
        {
            try
            {
                var weakness = await _context.TypeWeaknesses
                    .FirstOrDefaultAsync(tw => tw.AttackingTypeId == attackingTypeId && tw.DefendingTypeId == defendingTypeId);

                decimal multiplier = weakness?.Multiplier ?? 1.0m; // Mặc định là 1.0 (normal effectiveness)
                
                return Ok(new { multiplier });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating effectiveness");
                return StatusCode(500, new { message = "Có lỗi xảy ra" });
            }
        }

        /// <summary>
        /// DEBUG: Kiểm tra connection và count records
        /// </summary>
        [HttpGet("debug")]
        public async Task<ActionResult> DebugDatabase()
        {
            try
            {
                // Test connection
                var canConnect = await _context.Database.CanConnectAsync();
                var connectionString = _context.Database.GetConnectionString();
                
                // Count records
                var typeCount = await _context.PokemonTypes.CountAsync();
                var allTypes = await _context.PokemonTypes.ToListAsync();
                
                return Ok(new 
                { 
                    canConnect,
                    connectionString,
                    typeCount,
                    types = allTypes.Select(t => new { t.Id, t.Name, t.ColorCode }).ToList(),
                    message = "Connection test successful"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Debug error");
                return StatusCode(500, new { 
                    message = ex.Message, 
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// ADMIN: Force re-seed database (Admin only)
        /// </summary>
        [HttpPost("reseed")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> ReseedDatabase()
        {
            try
            {
                // Xóa và tạo lại database
                await _context.Database.EnsureDeletedAsync();
                await _context.Database.EnsureCreatedAsync();
                
                var typeCount = await _context.PokemonTypes.CountAsync();
                
                return Ok(new { 
                    message = "Database recreated successfully",
                    typeCount = typeCount,
                    note = "All Pokemon types have been reseeded"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reseed error");
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    // DTOs cho Type
    public class TypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
    }

    public class TypeEffectivenessDto
    {
        public string AttackingType { get; set; } = string.Empty;
        public string DefendingType { get; set; } = string.Empty;
        public decimal Multiplier { get; set; }
    }
}