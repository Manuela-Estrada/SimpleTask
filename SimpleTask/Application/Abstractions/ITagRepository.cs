using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface ITagRepository
    {
        Task AddAsync(Tag tag);
        Task<Tag?> GetByIdAsync(Guid tagId);
        Task<Tag?> GetByNameAsync(string name);
        Task<IEnumerable<Tag>> GetByTaskIdAsync(Guid taskId);
    }
}
