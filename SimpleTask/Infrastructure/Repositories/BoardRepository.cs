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
    public class BoardRepository : IBoardRepository
    {
        private readonly AppDbContext _context;

        public BoardRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(Board board)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));
            await _context.Boards.AddAsync(board);
        }

        public async Task<Board?> GetByIdAsync(Guid boardId)
        {
            return await _context.Boards.FindAsync(boardId);
        }

        public async Task<Board?> GetByNameAsync(Guid organizationId, string name)
        {
            return await _context.Boards
                .FirstOrDefaultAsync(b => b.OrganizationId == organizationId && b.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Board>> GetByOrganizationIdAsync(Guid organizationId)
        {
            return await _context.Boards
                .Where(b => b.OrganizationId == organizationId)
                .ToListAsync();
        }
    }
}
