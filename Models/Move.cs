using System.ComponentModel.DataAnnotations;

namespace Create_database_for_Pokemon.Models
{
    public class Move
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public int TypeId { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public int PP { get; set; }
        public string Category { get; set; } = string.Empty; // Physical, Special, Status
        public string? Description { get; set; }
        
        public virtual PokemonType Type { get; set; } = null!;
        public virtual ICollection<PokemonMove> PokemonMoves { get; set; } = new List<PokemonMove>();
    }

    public class PokemonMove
    {
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public int MoveId { get; set; }
        public int LearnLevel { get; set; }
        public string LearnMethod { get; set; } = string.Empty; // Level, TM, Egg, Tutor
        
        public virtual Pokemon Pokemon { get; set; } = null!;
        public virtual Move Move { get; set; } = null!;
    }
}