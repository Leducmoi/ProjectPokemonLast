using System.ComponentModel.DataAnnotations;

namespace Create_database_for_Pokemon.Models
{
    public class PokemonType
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(7)]
        public string ColorCode { get; set; } = string.Empty; // Hex color
        
        public string? IconUrl { get; set; }
        
        // SỬA: Chỉ giữ 1 navigation property tổng quát
        public virtual ICollection<PokemonTypeRelation> PokemonTypeRelations { get; set; } = new List<PokemonTypeRelation>();
        public virtual ICollection<TypeWeakness> WeaknessFrom { get; set; } = new List<TypeWeakness>();
        public virtual ICollection<TypeWeakness> WeaknessTo { get; set; } = new List<TypeWeakness>();
    }

    public class TypeWeakness
    {
        public int Id { get; set; }
        public int AttackingTypeId { get; set; }
        public int DefendingTypeId { get; set; }
        public decimal Multiplier { get; set; } // 0.5, 1.0, 2.0, etc.
        
        public virtual PokemonType AttackingType { get; set; } = null!;
        public virtual PokemonType DefendingType { get; set; } = null!;
    }
}