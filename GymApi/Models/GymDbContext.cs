using Microsoft.EntityFrameworkCore;

namespace GymApi.Models
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
    }
}
