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
        Task<List<TaskItem>> GetByBoardIdAndStatusAsync(Guid boardId, TaskItemStatus status);
        Task<IEnumerable<TaskItem>> GetByTagNameAsync(string tagName, Guid boardId);
        Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskItemStatus status, Guid boardId);
        Task<IEnumerable<TaskItem>> GetByNameAsync(string name, Guid boardId);
        Task<IEnumerable<TaskItem>> GetByAssignedUserIdAsync(Guid userId, Guid boardId);

        void Update(TaskItem task);
        void Delete(Guid taskId);
    }
}
