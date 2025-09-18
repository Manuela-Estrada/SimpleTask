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
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, ErrorOr<Guid>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITagRepository _tagRepository;
        private readonly ITaskTagRepository _taskTagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTaskCommandHandler(
            ITaskRepository taskRepository,
            ITagRepository tagRepository,
            ITaskTagRepository taskTagRepository,
            IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _tagRepository = tagRepository;
            _taskTagRepository = taskTagRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(UpdateTaskCommand command, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task is null || !task.IsActive)
            {
                return Errors.Tasks.TaskNotFound;
            }

            //no se puede modificar si ya está completada
            if (task.Status == TaskItemStatus.Done)
            {
                return Errors.Tasks.TaskAlreadyCompleted;
            }

            // Actualizar propiedades básicas
            task.Title = command.Title;
            task.Description = command.Description;
            task.Status = command.Status;
            task.DueDate = command.DueDate;
            task.AssignedToId = command.AssignedUserId;

            // Actualizar tags
            var existingTags = await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId);

            // Eliminar los que ya no están en el request
            foreach (var oldTag in existingTags)
            {
                if (!command.Tags.Any(t => t.Name.Equals(oldTag.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    await _taskTagRepository.RemoveAsync(task.TaskId, oldTag.TagId);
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

                if (!existingTags.Any(et => et.Name.Equals(tag.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    await _taskTagRepository.AddAsync(task.TaskId, tag.TagId);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.TaskId;
        }
    }

}
