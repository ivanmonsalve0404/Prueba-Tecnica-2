using System.Collections.Generic;
using System.Threading.Tasks;
using DomainTask = TaskManager.Domain.Entities.Task;

namespace TaskManager.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<DomainTask>> GetAllAsync();
        Task<DomainTask?> GetByIdAsync(int id);
        Task AddAsync(DomainTask task);
        Task UpdateAsync(DomainTask task);
        Task DeleteAsync(int id);
    }
}
