using Application.Abstractions;
using Domain.Enums;
using Domain.Modelos;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserOrganizationRepository : IUserOrganizationRepository
    {
        private readonly AppDbContext _context;

        public UserOrganizationRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddUserToOrganizationAsync(Guid userId, Guid organizationId, UserRole rol)
        {
            var userOrganization = new UserOrganization
            {
                UserId = userId,
                OrganizationId = organizationId,
                Role = rol
            };
            await _context.UserOrganizations.AddAsync(userOrganization);
        }

        public async Task<bool> RemoveUserFromOrganizationAsync(Guid userId, Guid organizationId)
        {
            var userOrganization = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == userId && uo.OrganizationId == organizationId);

            if (userOrganization == null)
                return false;

            _context.UserOrganizations.Remove(userOrganization);
            return true;
        }

        public async Task<bool> IsUserInOrganizationAsync(Guid userId, Guid organizationId)
        {
            return await _context.UserOrganizations
                .AnyAsync(uo => uo.UserId == userId && uo.OrganizationId == organizationId);
        }
        public async Task<List<UserOrganization>> GetUsersByOrganizationIdAsync(Guid organizationId)
        {
            return await _context.UserOrganizations
                .Where(uo => uo.OrganizationId == organizationId)
                .ToListAsync();
        }

    }
}
