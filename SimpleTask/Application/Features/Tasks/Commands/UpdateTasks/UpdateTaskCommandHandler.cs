using Application.Abstractions;
using Application.Common.Errors;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.UpdateTasks
{
    public sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, ErrorOr<Guid>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITagRepository _tagRepository;
        private readonly ITaskTagRepository _taskTagRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTaskCommandHandler(
            ITaskRepository taskRepository,
            ITagRepository tagRepository,
            ITaskTagRepository taskTagRepository,
            IUserRepository userRepository,
            IUserOrganizationRepository userOrganizationRepository,
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _tagRepository = tagRepository;
            _taskTagRepository = taskTagRepository;
            _userRepository = userRepository;
            _userOrganizationRepository = userOrganizationRepository;
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(UpdateTaskCommand command, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task is null || !task.IsActive)
            {
                return Errors.Tasks.TaskNotFound;
            }

            // No se puede modificar si ya está completada
            if (task.Status == TaskItemStatus.Done)
            {
                return Errors.Tasks.TaskAlreadyCompleted;
            }

            // Validar que el board existe y está activo
            var board = await _boardRepository.GetByIdAsync(command.BoardId);
            if (board == null || !board.IsActive)
            {
                return Errors.Boards.NotFound;
            }

            // Validar usuario asignado si AssignedUserId no es null
            if (command.AssignedUserId != null)
            {
                var assignedTo = await _userRepository.GetByIdAsync(command.AssignedUserId.Value);
                if (assignedTo == null || !assignedTo.IsActive)
                {
                    return Errors.Users.UserNotFound;
                }

                var isMember = await _userOrganizationRepository.IsUserInOrganizationAsync(command.AssignedUserId.Value, board.OrganizationId);
                if (!isMember)
                {
                    return Errors.Tasks.UserIsNotMember;
                }
            }

            // Actualizar propiedades básicas
            task.Title = command.Title;
            task.Description = command.Description;
            task.Status = command.Status;
            task.DueDate = command.DueDate;
            task.AssignedToId = command.AssignedUserId;
            task.BoardId = command.BoardId;

            // Actualizar tags
            var existingTags = (await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId)).ToList();

            // Si el request no trae tags, eliminamos todos los existentes
            if (command.Tags == null || !command.Tags.Any())
            {
                foreach (var oldTag in existingTags)
                {
                    await _taskTagRepository.RemoveAsync(task.TaskId, oldTag.TagId);
                }
            }
            else
            {
                // Eliminar los que ya no están en el request
                if (existingTags.Any())
                {
                    foreach (var oldTag in existingTags)
                    {
                        if (!command.Tags.Any(t =>
                            t.Name.Equals(oldTag.Name, StringComparison.OrdinalIgnoreCase)))
                        {
                            await _taskTagRepository.RemoveAsync(task.TaskId, oldTag.TagId);
                        }
                    }
                }

                // Agregar nuevos o vincular existentes
                foreach (var tagDto in command.Tags)
                {
                    var tag = await _tagRepository.GetByNameAsync(tagDto.Name);
                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            TagId = Guid.NewGuid(),
                            Name = tagDto.Name,
                            Color = tagDto.Color
                        };
                        await _tagRepository.AddAsync(tag);
                    }

                    if (!existingTags.Any(et =>
                        et.Name.Equals(tag.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        await _taskTagRepository.AddAsync(task.TaskId, tag.TagId);
                    }
                }
            }


            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.TaskId;
        }
    }
}
