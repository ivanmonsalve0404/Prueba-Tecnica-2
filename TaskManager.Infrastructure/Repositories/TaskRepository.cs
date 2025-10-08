using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Infrastructure.Persistence;
using DomainTask = TaskManager.Domain.Entities.Task;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository // Implementa interface
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DomainTask>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<DomainTask?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task AddAsync(DomainTask task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DomainTask task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}
