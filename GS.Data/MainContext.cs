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

        public DbSet<Game> Game { get; set; }
    }
}
