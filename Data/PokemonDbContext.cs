using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Create_database_for_Pokemon.Models;

namespace Create_database_for_Pokemon.Data
{
    public class PokemonDbContext : IdentityDbContext<User>
    {
        public PokemonDbContext(DbContextOptions<PokemonDbContext> options) : base(options)
        {
        }

        public DbSet<Pokemon> Pokemon { get; set; }
        public DbSet<PokemonType> PokemonTypes { get; set; }
        public DbSet<PokemonTypeRelation> PokemonTypeRelations { get; set; }
        public DbSet<TypeWeakness> TypeWeaknesses { get; set; }
        public DbSet<Move> Moves { get; set; }
        public DbSet<PokemonMove> PokemonMoves { get; set; }
        public DbSet<Evolution> Evolutions { get; set; }
        public DbSet<PokemonForm> PokemonForms { get; set; }
        public DbSet<PokemonFormMove> PokemonFormMoves { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure table names
            builder.Entity<Pokemon>().ToTable("Pokemon");
            builder.Entity<PokemonType>().ToTable("PokemonTypes");
            builder.Entity<Move>().ToTable("Moves");

            // Pokemon Type Relations - QUAN TRỌNG: Sửa relationship
            builder.Entity<PokemonTypeRelation>(entity =>
            {
                entity.ToTable("PokemonTypeRelations");

                entity.HasOne(ptr => ptr.Pokemon)
                    .WithMany(p => p.Types)
                    .HasForeignKey(ptr => ptr.PokemonId)
                    .OnDelete(DeleteBehavior.Cascade);

                // FIX: Sửa relationship với PokemonType
                entity.HasOne(ptr => ptr.Type)
                    .WithMany(pt => pt.PokemonTypeRelations) // ← Thay WithMany() thành này
                    .HasForeignKey(ptr => ptr.TypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Index để tối ưu và tránh duplicate
                entity.HasIndex(ptr => new { ptr.PokemonId, ptr.TypeId }).IsUnique();
            });

            // Type Weaknesses
            builder.Entity<TypeWeakness>(entity =>
            {
                entity.ToTable("TypeWeaknesses");

                entity.HasOne(tw => tw.AttackingType)
                    .WithMany(pt => pt.WeaknessFrom)
                    .HasForeignKey(tw => tw.AttackingTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(tw => tw.DefendingType)
                    .WithMany(pt => pt.WeaknessTo)
                    .HasForeignKey(tw => tw.DefendingTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Tránh duplicate weakness
                entity.HasIndex(tw => new { tw.AttackingTypeId, tw.DefendingTypeId }).IsUnique();
                entity.Property(tw => tw.Multiplier).HasColumnType("decimal(3,2)");
            });

            // Pokemon Moves
            builder.Entity<PokemonMove>(entity =>
            {
                entity.ToTable("PokemonMoves");

                entity.HasOne(pm => pm.Pokemon)
                    .WithMany(p => p.Moves)
                    .HasForeignKey(pm => pm.PokemonId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pm => pm.Move)
                    .WithMany(m => m.PokemonMoves)
                    .HasForeignKey(pm => pm.MoveId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Tránh duplicate move cho cùng Pokemon + Learn method
                entity.HasIndex(pm => new { pm.PokemonId, pm.MoveId, pm.LearnMethod }).IsUnique();
            });

            // Evolutions
            builder.Entity<Evolution>(entity =>
            {
                entity.ToTable("Evolutions");

                entity.HasOne(e => e.FromPokemon)
                    .WithMany(p => p.EvolutionsFrom)
                    .HasForeignKey(e => e.FromPokemonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ToPokemon)
                    .WithMany(p => p.EvolutionsTo)
                    .HasForeignKey(e => e.ToPokemonId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Tránh duplicate evolution path
                entity.HasIndex(e => new { e.FromPokemonId, e.ToPokemonId }).IsUnique();
            });

            // Pokemon Forms
            builder.Entity<PokemonForm>(entity =>
            {
                entity.ToTable("PokemonForms");

                entity.HasOne(pf => pf.Pokemon)
                    .WithMany(p => p.Forms)
                    .HasForeignKey(pf => pf.PokemonId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(pf => new { pf.PokemonId, pf.FormName }).IsUnique();
            });

            // Pokemon Form Moves
            builder.Entity<PokemonFormMove>(entity =>
            {
                entity.ToTable("PokemonFormMoves");

                entity.HasOne(pfm => pfm.Form)
                    .WithMany(pf => pf.UniqueMoves)
                    .HasForeignKey(pfm => pfm.FormId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pfm => pfm.Move)
                    .WithMany()
                    .HasForeignKey(pfm => pfm.MoveId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(pfm => new { pfm.FormId, pfm.MoveId }).IsUnique();
            });

            // Move configuration
            builder.Entity<Move>(entity =>
            {
                entity.ToTable("Moves");

                entity.HasOne(m => m.Type)
                    .WithMany()
                    .HasForeignKey(m => m.TypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(m => m.Name).IsUnique();
            });

            // Unique constraints
            builder.Entity<Pokemon>()
                .HasIndex(p => p.NationalDexNumber)
                .IsUnique();

            builder.Entity<PokemonType>()
                .HasIndex(pt => pt.Name)
                .IsUnique();

            // Configure decimal precision
            builder.Entity<Pokemon>(entity =>
            {
                entity.Property(p => p.Height).HasColumnType("decimal(5,2)");
                entity.Property(p => p.Weight).HasColumnType("decimal(6,2)");
            });

            // Seed data
            SeedPokemonTypes(builder);
            SeedTypeWeaknesses(builder);
        }

        private void SeedPokemonTypes(ModelBuilder builder)
        {
            var types = new[]
            {
                new PokemonType { Id = 1, Name = "Normal", ColorCode = "#A8A878" },
                new PokemonType { Id = 2, Name = "Fire", ColorCode = "#F08030" },
                new PokemonType { Id = 3, Name = "Water", ColorCode = "#6890F0" },
                new PokemonType { Id = 4, Name = "Electric", ColorCode = "#F8D030" },
                new PokemonType { Id = 5, Name = "Grass", ColorCode = "#78C850" },
                new PokemonType { Id = 6, Name = "Ice", ColorCode = "#98D8D8" },
                new PokemonType { Id = 7, Name = "Fighting", ColorCode = "#C03028" },
                new PokemonType { Id = 8, Name = "Poison", ColorCode = "#A040A0" },
                new PokemonType { Id = 9, Name = "Ground", ColorCode = "#E0C068" },
                new PokemonType { Id = 10, Name = "Flying", ColorCode = "#A890F0" },
                new PokemonType { Id = 11, Name = "Psychic", ColorCode = "#F85888" },
                new PokemonType { Id = 12, Name = "Bug", ColorCode = "#A8B820" },
                new PokemonType { Id = 13, Name = "Rock", ColorCode = "#B8A038" },
                new PokemonType { Id = 14, Name = "Ghost", ColorCode = "#705898" },
                new PokemonType { Id = 15, Name = "Dragon", ColorCode = "#7038F8" },
                new PokemonType { Id = 16, Name = "Dark", ColorCode = "#705848" },
                new PokemonType { Id = 17, Name = "Steel", ColorCode = "#B8B8D0" },
                new PokemonType { Id = 18, Name = "Fairy", ColorCode = "#EE99AC" }
            };

            builder.Entity<PokemonType>().HasData(types);
        }

        private void SeedTypeWeaknesses(ModelBuilder builder)
        {
            // Basic type effectiveness (có thể mở rộng sau)
            var weaknesses = new[]
            {
                // Fire weaknesses
                new TypeWeakness { Id = 1, AttackingTypeId = 3, DefendingTypeId = 2, Multiplier = 2.0m }, // Water > Fire
                new TypeWeakness { Id = 2, AttackingTypeId = 9, DefendingTypeId = 2, Multiplier = 2.0m }, // Ground > Fire
                new TypeWeakness { Id = 3, AttackingTypeId = 13, DefendingTypeId = 2, Multiplier = 2.0m }, // Rock > Fire
                
                // Water weaknesses
                new TypeWeakness { Id = 4, AttackingTypeId = 5, DefendingTypeId = 3, Multiplier = 2.0m }, // Grass > Water
                new TypeWeakness { Id = 5, AttackingTypeId = 4, DefendingTypeId = 3, Multiplier = 2.0m }, // Electric > Water
                
                // Grass weaknesses
                new TypeWeakness { Id = 6, AttackingTypeId = 2, DefendingTypeId = 5, Multiplier = 2.0m }, // Fire > Grass
                new TypeWeakness { Id = 7, AttackingTypeId = 6, DefendingTypeId = 5, Multiplier = 2.0m }, // Ice > Grass
                new TypeWeakness { Id = 8, AttackingTypeId = 8, DefendingTypeId = 5, Multiplier = 2.0m }, // Poison > Grass
                new TypeWeakness { Id = 9, AttackingTypeId = 10, DefendingTypeId = 5, Multiplier = 2.0m }, // Flying > Grass
                new TypeWeakness { Id = 10, AttackingTypeId = 12, DefendingTypeId = 5, Multiplier = 2.0m }, // Bug > Grass
            };

            builder.Entity<TypeWeakness>().HasData(weaknesses);
        }
    }
}