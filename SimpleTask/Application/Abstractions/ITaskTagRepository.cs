using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface ITaskTagRepository
    {
        Task AddAsync(Guid taskId, Guid tagId);
        Task<bool> RemoveAsync(Guid taskId, Guid tagId);
        Task<IEnumerable<Tag>> GetTagsByTaskIdAsync(Guid taskId);
        Task<IEnumerable<TaskItem>> GetTasksByTagIdAsync(Guid tagId);
        Task<Dictionary<Guid, List<Tag>>> GetTagsForTasksAsync(IEnumerable<Guid> taskIds);
    }
}
