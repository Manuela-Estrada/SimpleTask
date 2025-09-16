using Application.Abstractions;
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
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly AppDbContext _context;
        public OrganizationRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(Organization organization)
        {
            if (organization == null)
                throw new ArgumentNullException(nameof(organization));
            await _context.Organizations.AddAsync(organization);
        }

        public async Task<Organization?> GetByIdAsync(Guid organizationId)
        {
            return await _context.Organizations.FindAsync(organizationId);
        }

        public async Task<IEnumerable<Organization>> GetByUserId(Guid userId)
        {
            return await _context.UserOrganizations
                .Where(uo => uo.UserId == userId)
                .Select(uo => uo.Organization)
                .ToListAsync();
        }
    }
}
