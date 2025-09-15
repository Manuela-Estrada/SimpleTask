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
        Task<TaskItem?> GetByIdAsync(int taskId);
        Task<IEnumerable<TaskItem>> GetByBoardIdAsync(int boardId);
        Task<IEnumerable<TaskItem>> GetByTagIdAsync(int tagId);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int taskId);
    }
}
