using presenceapp.Entities;
using Microsoft.EntityFrameworkCore;

namespace presenceapp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Permission> Permissions => Set<Permission>();
    }
}
