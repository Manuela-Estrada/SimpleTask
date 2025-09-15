using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface ITaskTagRepository
    {
        Task AddAsync(int taskId, int tagId);
        Task RemoveAsync(int taskId, int tagId);
        Task<IEnumerable<int>> GetTagIdsByTaskIdAsync(int taskId);
        Task<IEnumerable<int>> GetTaskIdsByTagIdAsync(int tagId);
    }
}
