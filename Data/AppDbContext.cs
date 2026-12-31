using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BrandModel> Brands { get; set; } = null!;
        public DbSet<BeerModel> Beers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BrandModel>()
                .ToTable("Brand");

            modelBuilder.Entity<BeerModel>(entity =>
            {
                entity.ToTable("Beer");
                entity.HasOne<BrandModel>()
                    .WithMany()
                    .HasForeignKey(beer => beer.BrandId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BrandModel>()
                .HasIndex(b => b.Name)
                .IsUnique();
        }
    }
}
