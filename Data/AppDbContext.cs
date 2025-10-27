using Esports_CMS.Models;
using Microsoft.EntityFrameworkCore;

namespace ESportsCMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<College> Colleges { get; set; }
    }
}
