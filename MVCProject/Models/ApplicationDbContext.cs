using Microsoft.EntityFrameworkCore;
using MVCProject.Models.Entity;

namespace MVCProject.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet for TaskItem entity
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Seed some initial data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Sample Task",
                    Description = "This is a seeded task",
                    Status = MVCProject.Models.Entity.WorkStatus.Todo,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

    }
}
