using Microsoft.EntityFrameworkCore;
using DomainTask = TaskManager.Domain.Entities.Task;

namespace TaskManager.Infrastructure.Persistence
{
    public class TaskDbContext : DbContext // Implementa DbContext
    {
        public DbSet<DomainTask> Tasks { get; set; } // DbSet para Tasks

        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data inicial (opcional, para demo)
            modelBuilder.Entity<DomainTask>().HasData(
                new DomainTask { Id = 1, Title = "Tarea de ejemplo 1", IsCompleted = false },
                new DomainTask { Id = 2, Title = "Tarea de ejemplo 2", IsCompleted = true }
            );
        }
    }
}
