using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;

namespace Game.Infrastructure.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

        private static string SerializeCrewIds(System.Collections.Generic.List<Guid> v)
        {
            return System.Text.Json.JsonSerializer.Serialize(v);
        }

        private static System.Collections.Generic.List<Guid> DeserializeCrewIds(string v)
        {
            return System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.List<Guid>>(v) ?? new System.Collections.Generic.List<Guid>();
        }

        public DbSet<Player> Players { get; set; } = null!;
        public DbSet<CrewMember> CrewMembers { get; set; } = null!;
        public DbSet<District> Districts { get; set; } = null!;
        public DbSet<Operation> Operations { get; set; } = null!;
        public DbSet<BusinessUpgrade> BusinessUpgrades { get; set; } = null!;
        public DbSet<Game.Domain.Models.RefreshToken> RefreshTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Player>(b =>
            {
                b.HasKey(p => p.Id);
                b.OwnsOne(p => p.Resources);
                // convert primitive list of crew ids to JSON for now using explicit ValueConverter
                var converter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<System.Collections.Generic.List<Guid>, string>(
                    v => SerializeCrewIds(v),
                    v => DeserializeCrewIds(v));

                b.Property(p => p.CrewIds).HasConversion(converter);
            });

            modelBuilder.Entity<Operation>(b =>
            {
                b.HasKey(o => o.Id);
                b.Property(o => o.Status).HasConversion<string>();
                b.HasMany(o => o.CrewLinks).WithOne(oc => oc.Operation).HasForeignKey(oc => oc.OperationId);
            });

            modelBuilder.Entity<OperationCrew>(b =>
            {
                b.HasKey(k => new { k.OperationId, k.CrewMemberId });
                b.HasOne(k => k.CrewMember).WithMany().HasForeignKey(k => k.CrewMemberId);
            });

            modelBuilder.Entity<Game.Domain.Models.RefreshToken>(b =>
            {
                b.HasKey(r => r.Id);
                b.Property(r => r.Token).IsRequired();
                b.Property(r => r.ExpiresUtc).IsRequired();
                b.Property(r => r.Revoked).HasDefaultValue(false);
                b.HasIndex(r => r.Token).IsUnique();
            });
        }
    }
}
