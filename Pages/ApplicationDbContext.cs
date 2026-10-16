using Microsoft.EntityFrameworkCore;

namespace MantapBases
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Maps to your dbo.Users database table
        public DbSet<User> Users { get; set; }
    }
}