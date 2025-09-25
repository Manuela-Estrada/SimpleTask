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
    public class TaskTagRepository : ITaskTagRepository
    {
        private readonly AppDbContext _context;
        public TaskTagRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task AddAsync(Guid taskId, Guid tagId)
        {
            var taskTag = new TaskTag
            {
                TaskId = taskId,
                TagId = tagId
            };
            await _context.TaskTags.AddAsync(taskTag);
        }
        public async Task<bool> RemoveAsync(Guid taskId, Guid tagId)
        {
            var taskTag = await _context.TaskTags
                .FirstOrDefaultAsync(tt => tt.TaskId == taskId && tt.TagId == tagId);
            if (taskTag == null)
                return false;
            _context.TaskTags.Remove(taskTag);
            return true;
        }

        public async Task<IEnumerable<Tag>> GetTagsByTaskIdAsync(Guid taskId)
        {
            return await _context.TaskTags
                .Where(tt => tt.TaskId == taskId)
                .Include(tt => tt.Tag)
                .Select(tt => tt.Tag!)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByTagIdAsync(Guid tagId)
        {
            return await _context.TaskTags
                .Where(tt => tt.TagId == tagId)
                .Include(tt => tt.Task)
                .Select(tt => tt.Task!)
                .ToListAsync();
        }

        public async Task<Dictionary<Guid, List<Tag>>> GetTagsForTasksAsync(IEnumerable<Guid> taskIds)
        {
            return await _context.TaskTags
                .Where(tt => taskIds.Contains(tt.TaskId))
                .Include(tt => tt.Tag)
                .GroupBy(tt => tt.TaskId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g => g.Select(tt => tt.Tag).ToList()
                );
        }
    }
}
