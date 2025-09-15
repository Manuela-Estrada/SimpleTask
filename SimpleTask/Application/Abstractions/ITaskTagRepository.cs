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
        Task RemoveAsync(Guid taskId, Guid tagId);
        Task<IEnumerable<Guid>> GetTagIdsByTaskIdAsync(Guid taskId);
        Task<IEnumerable<Guid>> GetTaskIdsByTagIdAsync(Guid tagId);
    }
}
