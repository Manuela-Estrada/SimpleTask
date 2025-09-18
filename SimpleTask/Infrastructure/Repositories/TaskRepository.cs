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
                .Where(t => t.BoardId == boardId && t.IsActive)
                .ToListAsync();
        }
        public async Task<List<TaskItem>> GetByBoardIdAndStatusAsync(Guid boardId, TaskItemStatus status)
        {
            return await _context.Tasks
                .Where(t => t.BoardId == boardId && t.Status == status && t.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByTagNameAsync(string tagName, Guid boardId)
        {
            var normalizedTagName = tagName.ToLower();

            return await _context.TaskTags
                .Where(tt => tt.Tag != null && tt.Tag.Name.ToLower() == normalizedTagName && tt.Task.BoardId == boardId && tt.Task.IsActive)
                .Include(tt => tt.Task)
                .Select(tt => tt.Task!)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskItemStatus status, Guid boardId)
        {
            return await _context.Tasks
                .Where(t => t.BoardId == boardId && t.Status == status && t.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByNameAsync(string name, Guid boardId)
        {
            return await _context.Tasks
                .Where(t => t.BoardId == boardId &&
                            t.IsActive &&
                            t.Title.ToLower().Contains(name.ToLower()))
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByAssignedUserIdAsync(Guid userId, Guid boardId)
        {
            return await _context.Tasks
                .Where(t => t.BoardId == boardId && t.AssignedToId == userId && t.IsActive)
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
