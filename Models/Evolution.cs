using System.ComponentModel.DataAnnotations;

namespace Create_database_for_Pokemon.Models
{
    public class Evolution
    {
        public int Id { get; set; }
        public int FromPokemonId { get; set; }
        public int ToPokemonId { get; set; }
        
        public int? RequiredLevel { get; set; }
        public string? RequiredItem { get; set; }
        public bool? RequiresTrade { get; set; }
        public int? RequiredFriendship { get; set; }
        public string? TimeOfDay { get; set; } // Day, Night, Any
        public string? Location { get; set; }
        public string? SpecialCondition { get; set; }
        
        public virtual Pokemon FromPokemon { get; set; } = null!;
        public virtual Pokemon ToPokemon { get; set; } = null!;
    }

    public class PokemonForm
    {
        public int Id { get; set; }
        public int PokemonId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FormName { get; set; } = string.Empty;
        
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        
        // Stats differences (nullable means same as base form)
        public int? HP { get; set; }
        public int? Attack { get; set; }
        public int? Defense { get; set; }
        public int? SpecialAttack { get; set; }
        public int? SpecialDefense { get; set; }
        public int? Speed { get; set; }
        
        public virtual Pokemon Pokemon { get; set; } = null!;
        public virtual ICollection<PokemonFormMove> UniqueMoves { get; set; } = new List<PokemonFormMove>();
    }

    public class PokemonFormMove
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public int MoveId { get; set; }
        
        public virtual PokemonForm Form { get; set; } = null!;
        public virtual Move Move { get; set; } = null!;
    }
}