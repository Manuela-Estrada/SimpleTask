using Application.Abstractions;
using Application.Common.Errors;
using Application.Tags.DTO;
using Application.Tasks.DTO;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Tasks.GetFiltered
{
    public sealed class GetFilteredTasksQueryHandler : IRequestHandler<GetFilteredTasksQuery, ErrorOr<List<TaskDTO>>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITaskTagRepository _taskTagRepository;
        private readonly IUserRepository _userRepository;

        public GetFilteredTasksQueryHandler(
            ITaskRepository taskRepository,
            ITaskTagRepository taskTagRepository,
            IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _taskTagRepository = taskTagRepository;
            _userRepository = userRepository;
        }

        public async Task<ErrorOr<List<TaskDTO>>> Handle(GetFilteredTasksQuery query, CancellationToken cancellationToken)
        {
            // Base: todas las tareas activas del board con ese status
            var tasks = await _taskRepository.GetByBoardIdAndStatusAsync(query.BoardId, query.Status);

            if (!tasks.Any())
            {
                return Errors.Tasks.TaskNotFound;
            }

            // Filtrar por usuario asignado (opcional)
            if (query.AssignedUserId.HasValue)
            {
                tasks = tasks.Where(t => t.AssignedToId == query.AssignedUserId.Value).ToList();
            }

            // Filtrar por tag (opcional)
            if (!string.IsNullOrWhiteSpace(query.TagName))
            {
                var filtered = new List<TaskItem>();
                foreach (var task in tasks)
                {
                    var tags = await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId);
                    if (tags.Any(tag => tag.Name.Equals(query.TagName, StringComparison.OrdinalIgnoreCase)))
                    {
                        filtered.Add(task);
                    }
                }
                tasks = filtered;
            }

            // Construcción de DTOs
            var dtos = new List<TaskDTO>();
            foreach (var task in tasks)
            {
                var createdBy = await _userRepository.GetByIdAsync(task.CreatedById);
                var assignedTo = task.AssignedToId.HasValue
                    ? await _userRepository.GetByIdAsync(task.AssignedToId.Value)
                    : null;

                var tags = await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId);

                dtos.Add(new TaskDTO(
                    task.TaskId,
                    task.Title,
                    task.Description,
                    task.Status,
                    task.DueDate,
                    task.CreatedById,
                    createdBy?.Username ?? "Unknown",
                    task.AssignedToId,
                    assignedTo?.Username,
                    task.BoardId,
                    tags.Select(t => new TagDTO(t.Name, t.Color)).ToList()
                ));
            }

            return dtos;
        }
    }
}
