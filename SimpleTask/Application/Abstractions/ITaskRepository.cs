using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Modelos;

namespace Application.Abstractions
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);
        Task<TaskItem?> GetByIdAsync(Guid taskId);
        Task<IEnumerable<TaskItem>> GetByBoardIdAsync(Guid boardId);
        Task<IEnumerable<TaskItem>> GetByTagIdAsync(Guid tagId);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(Guid taskId);
    }
}
