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
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));
            await _context.Tasks.AddAsync(task);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid taskId)
        {
            return await _context.Tasks.FindAsync(taskId);
        }

        public async Task<IEnumerable<TaskItem>> GetByBoardIdAsync(Guid boardId)
        {
            return await _context.Tasks
                .Where(t => t.BoardId == boardId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByTagIdAsync(Guid tagId)
        {
            return await _context.TaskTags
                .Where(tt => tt.TagId == tagId && tt.Task != null)
                .Select(tt => tt.Task)
                .ToListAsync();
        }

        public void Update(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));
            _context.Tasks.Update(task);
        }

        public void Delete(Guid taskId)
        {
            var task = _context.Tasks.Find(taskId);
            if (task != null)
            {
                _context.Tasks.Remove(task);
            }
        }
    }
}
