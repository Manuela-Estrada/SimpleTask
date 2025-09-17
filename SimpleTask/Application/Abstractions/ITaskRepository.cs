using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;
using Domain.Modelos;

namespace Application.Abstractions
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);
        Task<TaskItem?> GetByIdAsync(Guid taskId);
        Task<IEnumerable<TaskItem>> GetByBoardIdAsync(Guid boardId);
        Task<IEnumerable<TaskItem>> GetByTagNameAsync(string tagName);
        Task<IEnumerable<TaskItem>> GetByStatusAsync(Guid boardId, TaskItemStatus status);

        void Update(TaskItem task);
        void Delete(Guid taskId);
    }
}
