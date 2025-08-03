using System.ComponentModel.DataAnnotations;

namespace Create_database_for_Pokemon.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public int NationalDexNumber { get; set; }
        
        // Base stats
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }
        
        // Physical characteristics
        public decimal Height { get; set; } // in meters
        public decimal Weight { get; set; } // in kg
        public string GenderRatio { get; set; } = string.Empty; // "50% M / 50% F", "100% M", "Genderless"
        
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ICollection<PokemonTypeRelation> Types { get; set; } = new List<PokemonTypeRelation>();
        public virtual ICollection<PokemonMove> Moves { get; set; } = new List<PokemonMove>();
        public virtual ICollection<PokemonForm> Forms { get; set; } = new List<PokemonForm>();
        public virtual ICollection<Evolution> EvolutionsFrom { get; set; } = new List<Evolution>();
        public virtual ICollection<Evolution> EvolutionsTo { get; set; } = new List<Evolution>();
    }

    public class PokemonTypeRelation
    {
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public int TypeId { get; set; }
        public bool IsPrimary { get; set; } // true for primary type, false for secondary
        
        public virtual Pokemon Pokemon { get; set; } = null!;
        public virtual PokemonType Type { get; set; } = null!;
    }
}