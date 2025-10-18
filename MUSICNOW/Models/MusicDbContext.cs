using Microsoft.EntityFrameworkCore;
using MUSICNOW.Models;

namespace MUSICNOW.Models
{
    public class MusicDbContext : DbContext
    {
        public MusicDbContext(DbContextOptions<MusicDbContext> options)
        : base(options) { }
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
    }
   
}
