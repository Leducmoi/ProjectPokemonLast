using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Create_database_for_Pokemon.Data;
using Create_database_for_Pokemon.Models;
using System.ComponentModel.DataAnnotations;

namespace Create_database_for_Pokemon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly PokemonDbContext _context;
        private readonly ILogger<PokemonController> _logger;

        public PokemonController(PokemonDbContext context, ILogger<PokemonController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// L?y danh sách Pokemon v?i phân trang và tìm ki?m
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<PokemonDto>>> GetPokemon(
            [FromQuery] string? name,
            [FromQuery] int[]? typeIds,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var query = _context.Pokemon
                    .Include(p => p.Types)
                        .ThenInclude(pt => pt.Type)
                    .AsQueryable();

                // Tìm ki?m theo tên
                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(p => p.Name.Contains(name));
                }

                // L?c theo type
                if (typeIds != null && typeIds.Length > 0)
                {
                    query = query.Where(p => p.Types.Any(pt => typeIds.Contains(pt.TypeId)));
                }

                // ??m t?ng s?
                var totalCount = await query.CountAsync();

                // Phân trang
                var pokemon = await query
                    .OrderBy(p => p.NationalDexNumber)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Chuy?n ??i sang DTO
                var pokemonDtos = pokemon.Select(p => new PokemonDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    NationalDexNumber = p.NationalDexNumber,
                    HP = p.HP,
                    Attack = p.Attack,
                    Defense = p.Defense,
                    SpecialAttack = p.SpecialAttack,
                    SpecialDefense = p.SpecialDefense,
                    Speed = p.Speed,
                    Height = p.Height,
                    Weight = p.Weight,
                    GenderRatio = p.GenderRatio,
                    ImageUrl = p.ImageUrl,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    Types = p.Types.Select(pt => new PokemonTypeDto
                    {
                        Id = pt.Type.Id,
                        Name = pt.Type.Name,
                        ColorCode = pt.Type.ColorCode,
                        IsPrimary = pt.IsPrimary
                    }).ToList()
                }).ToList();

                var result = new PaginatedResult<PokemonDto>
                {
                    Items = pokemonDtos,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Pokemon list");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// L?y thông tin chi ti?t Pokemon theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PokemonDto>> GetPokemonById(int id)
        {
            try
            {
                var pokemon = await _context.Pokemon
                    .Include(p => p.Types)
                        .ThenInclude(pt => pt.Type)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (pokemon == null)
                    return NotFound(new { message = "Pokemon không t?n t?i" });

                var pokemonDto = new PokemonDto
                {
                    Id = pokemon.Id,
                    Name = pokemon.Name,
                    NationalDexNumber = pokemon.NationalDexNumber,
                    HP = pokemon.HP,
                    Attack = pokemon.Attack,
                    Defense = pokemon.Defense,
                    SpecialAttack = pokemon.SpecialAttack,
                    SpecialDefense = pokemon.SpecialDefense,
                    Speed = pokemon.Speed,
                    Height = pokemon.Height,
                    Weight = pokemon.Weight,
                    GenderRatio = pokemon.GenderRatio,
                    ImageUrl = pokemon.ImageUrl,
                    Description = pokemon.Description,
                    CreatedAt = pokemon.CreatedAt,
                    UpdatedAt = pokemon.UpdatedAt,
                    Types = pokemon.Types.Select(pt => new PokemonTypeDto
                    {
                        Id = pt.Type.Id,
                        Name = pt.Type.Name,
                        ColorCode = pt.Type.ColorCode,
                        IsPrimary = pt.IsPrimary
                    }).ToList()
                };

                return Ok(pokemonDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Pokemon {PokemonId}", id);
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// T?o Pokemon m?i (Admin + DataEntry)
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "DataEntryOrAdmin")]
        public async Task<ActionResult<PokemonDto>> CreatePokemon([FromBody] CreatePokemonRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Ki?m tra National Dex Number ?ã t?n t?i ch?a
                var existingPokemon = await _context.Pokemon
                    .FirstOrDefaultAsync(p => p.NationalDexNumber == request.NationalDexNumber);
                
                if (existingPokemon != null)
                    return BadRequest(new { message = "National Dex Number ?ã t?n t?i" });

                // Ki?m tra Types có t?n t?i không
                if (request.TypeIds.Count == 0 || request.TypeIds.Count > 2)
                    return BadRequest(new { message = "Pokemon ph?i có 1-2 types" });

                var validTypes = await _context.PokemonTypes
                    .Where(t => request.TypeIds.Contains(t.Id))
                    .ToListAsync();

                if (validTypes.Count != request.TypeIds.Count)
                    return BadRequest(new { message = "M?t ho?c nhi?u Type không t?n t?i" });

                var currentUser = User.Identity?.Name ?? "Unknown";

                // T?o Pokemon m?i
                var pokemon = new Pokemon
                {
                    Name = request.Name,
                    NationalDexNumber = request.NationalDexNumber,
                    HP = request.HP,
                    Attack = request.Attack,
                    Defense = request.Defense,
                    SpecialAttack = request.SpecialAttack,
                    SpecialDefense = request.SpecialDefense,
                    Speed = request.Speed,
                    Height = request.Height,
                    Weight = request.Weight,
                    GenderRatio = request.GenderRatio,
                    ImageUrl = request.ImageUrl,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = currentUser,
                    UpdatedBy = currentUser
                };

                _context.Pokemon.Add(pokemon);
                await _context.SaveChangesAsync();

                // Thêm Types
                for (int i = 0; i < request.TypeIds.Count; i++)
                {
                    var pokemonType = new PokemonTypeRelation
                    {
                        PokemonId = pokemon.Id,
                        TypeId = request.TypeIds[i],
                        IsPrimary = i == 0 // Type ??u tiên là primary
                    };
                    _context.PokemonTypeRelations.Add(pokemonType);
                }

                await _context.SaveChangesAsync();

                // Load l?i v?i includes
                var createdPokemon = await _context.Pokemon
                    .Include(p => p.Types)
                        .ThenInclude(pt => pt.Type)
                    .FirstAsync(p => p.Id == pokemon.Id);

                var result = new PokemonDto
                {
                    Id = createdPokemon.Id,
                    Name = createdPokemon.Name,
                    NationalDexNumber = createdPokemon.NationalDexNumber,
                    HP = createdPokemon.HP,
                    Attack = createdPokemon.Attack,
                    Defense = createdPokemon.Defense,
                    SpecialAttack = createdPokemon.SpecialAttack,
                    SpecialDefense = createdPokemon.SpecialDefense,
                    Speed = createdPokemon.Speed,
                    Height = createdPokemon.Height,
                    Weight = createdPokemon.Weight,
                    GenderRatio = createdPokemon.GenderRatio,
                    ImageUrl = createdPokemon.ImageUrl,
                    Description = createdPokemon.Description,
                    CreatedAt = createdPokemon.CreatedAt,
                    UpdatedAt = createdPokemon.UpdatedAt,
                    Types = createdPokemon.Types.Select(pt => new PokemonTypeDto
                    {
                        Id = pt.Type.Id,
                        Name = pt.Type.Name,
                        ColorCode = pt.Type.ColorCode,
                        IsPrimary = pt.IsPrimary
                    }).ToList()
                };

                _logger.LogInformation("User {User} created Pokemon {PokemonName}", currentUser, pokemon.Name);
                return CreatedAtAction(nameof(GetPokemonById), new { id = pokemon.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Pokemon");
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// Xóa Pokemon (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeletePokemon(int id)
        {
            try
            {
                var pokemon = await _context.Pokemon.FindAsync(id);
                if (pokemon == null)
                    return NotFound(new { message = "Pokemon không t?n t?i" });

                _context.Pokemon.Remove(pokemon);
                await _context.SaveChangesAsync();

                var currentUser = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("User {User} deleted Pokemon {PokemonName}", currentUser, pokemon.Name);

                return Ok(new { message = "Xóa Pokemon thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Pokemon {PokemonId}", id);
                return StatusCode(500, new { message = "Có l?i x?y ra" });
            }
        }

        /// <summary>
        /// DEBUG: Test t?o Pokemon v?i detailed error info
        /// </summary>
        [HttpPost("debug")]
        [Authorize(Policy = "DataEntryOrAdmin")]
        public async Task<ActionResult> DebugCreatePokemon([FromBody] CreatePokemonRequest request)
        {
            try
            {
                _logger.LogInformation("DEBUG: Starting Pokemon creation with data: {@Request}", request);

                // 1. Ki?m tra ModelState
                if (!ModelState.IsValid)
                {
                    _logger.LogError("DEBUG: ModelState invalid: {@ModelState}", ModelState);
                    return BadRequest(new { message = "ModelState invalid", errors = ModelState });
                }

                // 2. Ki?m tra database connection
                var canConnect = await _context.Database.CanConnectAsync();
                _logger.LogInformation("DEBUG: Database can connect: {CanConnect}", canConnect);

                if (!canConnect)
                {
                    return StatusCode(500, new { message = "Cannot connect to database" });
                }

                // 3. Ki?m tra National Dex Number
                var existingPokemon = await _context.Pokemon
                    .FirstOrDefaultAsync(p => p.NationalDexNumber == request.NationalDexNumber);
                
                _logger.LogInformation("DEBUG: Existing Pokemon check - Found: {Found}", existingPokemon != null);

                if (existingPokemon != null)
                    return BadRequest(new { message = "National Dex Number ?ã t?n t?i" });

                // 4. Ki?m tra TypeIds
                _logger.LogInformation("DEBUG: TypeIds received: {@TypeIds}", request.TypeIds);

                if (request.TypeIds.Count == 0 || request.TypeIds.Count > 2)
                    return BadRequest(new { message = "Pokemon ph?i có 1-2 types" });

                // 5. Ki?m tra Types có t?n t?i không
                var allTypes = await _context.PokemonTypes.ToListAsync();
                _logger.LogInformation("DEBUG: All types in database: {@Types}", allTypes.Select(t => new { t.Id, t.Name }));

                var validTypes = await _context.PokemonTypes
                    .Where(t => request.TypeIds.Contains(t.Id))
                    .ToListAsync();

                _logger.LogInformation("DEBUG: Valid types found: {@ValidTypes}", validTypes.Select(t => new { t.Id, t.Name }));

                if (validTypes.Count != request.TypeIds.Count)
                    return BadRequest(new { message = "M?t ho?c nhi?u Type không t?n t?i", 
                        requestedIds = request.TypeIds, 
                        foundIds = validTypes.Select(t => t.Id) });

                // 6. Th? t?o Pokemon
                var currentUser = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("DEBUG: Current user: {User}", currentUser);

                var pokemon = new Pokemon
                {
                    Name = request.Name,
                    NationalDexNumber = request.NationalDexNumber,
                    HP = request.HP,
                    Attack = request.Attack,
                    Defense = request.Defense,
                    SpecialAttack = request.SpecialAttack,
                    SpecialDefense = request.SpecialDefense,
                    Speed = request.Speed,
                    Height = request.Height,
                    Weight = request.Weight,
                    GenderRatio = request.GenderRatio,
                    ImageUrl = request.ImageUrl,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = currentUser,
                    UpdatedBy = currentUser
                };

                _logger.LogInformation("DEBUG: Pokemon object created: {@Pokemon}", new { pokemon.Name, pokemon.NationalDexNumber });

                _context.Pokemon.Add(pokemon);
                await _context.SaveChangesAsync();

                _logger.LogInformation("DEBUG: Pokemon saved to database with ID: {PokemonId}", pokemon.Id);

                // 7. Thêm Types
                for (int i = 0; i < request.TypeIds.Count; i++)
                {
                    var pokemonType = new PokemonTypeRelation
                    {
                        PokemonId = pokemon.Id,
                        TypeId = request.TypeIds[i],
                        IsPrimary = i == 0
                    };
                    _context.PokemonTypeRelations.Add(pokemonType);
                    _logger.LogInformation("DEBUG: Added type relation: Pokemon {PokemonId} -> Type {TypeId}, Primary: {Primary}", 
                        pokemon.Id, request.TypeIds[i], i == 0);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("DEBUG: All type relations saved");

                return Ok(new { 
                    message = "Pokemon created successfully",
                    pokemonId = pokemon.Id,
                    name = pokemon.Name,
                    types = request.TypeIds
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DEBUG: Exception occurred during Pokemon creation");
                return StatusCode(500, new { 
                    message = "Exception occurred", 
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }

    // DTOs nh? ban ??u v?i ImageUrl ??n l?
    public class PokemonDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int NationalDexNumber { get; set; }
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string GenderRatio { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public List<PokemonTypeDto> Types { get; set; } = new List<PokemonTypeDto>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreatePokemonRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 1010)]
        public int NationalDexNumber { get; set; }

        [Required]
        [Range(1, 255)]
        public int HP { get; set; }

        [Required]
        [Range(1, 255)]
        public int Attack { get; set; }

        [Required]
        [Range(1, 255)]
        public int Defense { get; set; }

        [Required]
        [Range(1, 255)]
        public int SpecialAttack { get; set; }

        [Required]
        [Range(1, 255)]
        public int SpecialDefense { get; set; }

        [Required]
        [Range(1, 255)]
        public int Speed { get; set; }

        [Required]
        [Range(0.1, 50.0)]
        public decimal Height { get; set; }

        [Required]
        [Range(0.1, 1000.0)]
        public decimal Weight { get; set; }

        [Required]
        [MaxLength(50)]
        public string GenderRatio { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }

        [Required]
        public List<int> TypeIds { get; set; } = new List<int>();
    }

    public class PokemonTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class PaginatedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;
    }
}