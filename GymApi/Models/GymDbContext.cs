using Microsoft.EntityFrameworkCore;

namespace GymApi.Models
{
    public class GymdbContext : DbContext
    {
        public GymdbContext(DbContextOptions<GymdbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Lesson> Lessons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>().ToTable("members");
            modelBuilder.Entity<Lesson>().ToTable("lessons");

            modelBuilder.Entity<Lesson>()
                .HasMany(l => l.Members)
                .WithMany(m => m.Lessons)
                .UsingEntity<Dictionary<string, object>>(
                    "memberlesson",
                    j => j.HasOne<Member>().WithMany().HasForeignKey("MemberId"),
                    j => j.HasOne<Lesson>().WithMany().HasForeignKey("LessonId")
                );
        }
    }
}
