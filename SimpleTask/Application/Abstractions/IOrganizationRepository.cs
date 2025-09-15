using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IOrganizationRepository
    {
        Task AddAsync (Organization organization);
        Task<Organization?> GetByIdAsync (Guid organizationId);
        Task<IEnumerable<Organization>> GetByUserId(Guid userId);
    }
}
