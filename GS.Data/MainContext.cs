using GS.Domain.Domain;
using Microsoft.EntityFrameworkCore;

namespace GS.Data
{
    public class MainContext : DbContext
    {
        public MainContext(DbContextOptions options)
            : base(options)
        {
           
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasKey(g => g.Id);

                entity.Property(g => g.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(g => g.ReleaseDate);

                entity.Property(g => g.Inventory);

                entity.Property(g => g.ReturnRentDate);

                entity.Property(g => g.Price)
                      .HasPrecision(18, 2);
            });
        }

        public DbSet<Game> Game { get; set; }
    }
}
