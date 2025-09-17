using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IBoardRepository
    {
        Task AddAsync (Board board);
        Task<Board?> GetByIdAsync (Guid boardId);
        Task<Board?> GetByNameAsync (Guid organizationId,string name);
        Task<IEnumerable<Board>> GetByOrganizationIdAsync (Guid organizationId);
    }
}
