using Domain.Enums;
using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IUserOrganizationRepository
    {
        Task AddUserToOrganizationAsync(Guid userId, Guid organizationId, UserRole rol);
        Task<bool> RemoveUserFromOrganizationAsync(Guid userId, Guid organizationId);
        Task<bool> IsUserInOrganizationAsync(Guid userId, Guid organizationId);
        Task<List<UserOrganization>> GetUsersByOrganizationIdAsync(Guid organizationId);

    }
}
