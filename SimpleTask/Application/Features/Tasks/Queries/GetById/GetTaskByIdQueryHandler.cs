using Application.Abstractions;
using Application.Common.Errors;
using Application.Tags.DTO;
using Application.Tasks.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.GetById
{
    public sealed class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, ErrorOr<TaskDTO>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITaskTagRepository _taskTagRepository;
        private readonly IUserRepository _userRepository;

        public GetTaskByIdQueryHandler(
            ITaskRepository taskRepository,
            ITaskTagRepository taskTagRepository,
            IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _taskTagRepository = taskTagRepository;
            _userRepository = userRepository;
        }

        public async Task<ErrorOr<TaskDTO>> Handle(GetTaskByIdQuery query, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(query.TaskId);

            if (task == null || !task.IsActive)
            {
                return Errors.Tasks.TaskNotFound;
            }

            // Obtener usuarios
            var createdBy = await _userRepository.GetByIdAsync(task.CreatedById);
            var assignedTo = task.AssignedToId != null
                ? await _userRepository.GetByIdAsync(task.AssignedToId.Value)
                : null;

            // Obtener y mapear tags ordenados por nombre
            var tags = (await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId))
                .OrderBy(t => t.Name)
                .Select(t => new TagDTO(t.Name, t.Color))
                .ToList();

            var dto = new TaskDTO(
                task.TaskId,
                task.Title,
                task.Description,
                task.Status,
                task.DueDate,
                task.CreatedById,
                createdBy?.Username ?? string.Empty,
                task.AssignedToId,
                assignedTo?.Username ?? string.Empty,
                task.BoardId,
                tags
            );

            return dto;
        }
    }
}
