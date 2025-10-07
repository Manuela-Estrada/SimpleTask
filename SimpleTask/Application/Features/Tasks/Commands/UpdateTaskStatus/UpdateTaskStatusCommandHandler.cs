using Application.Abstractions;
using Application.Common.Errors;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.UpdateTaskStatus
{
    public sealed class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, ErrorOr<Guid>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTaskStatusCommandHandler(
            ITaskRepository taskRepository,
            IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(UpdateTaskStatusCommand command, CancellationToken cancellationToken)
        {
            // Validar que la tarea existe y está activa
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task is null || !task.IsActive)
            {
                return Errors.Tasks.TaskNotFound;
            }

            // No se puede modificar si ya está completada
            if (task.Status == Domain.Enums.TaskItemStatus.Done)
            {
                return Errors.Tasks.TaskAlreadyCompleted;
            }
            // Actualizar el estado de la tarea
            task.Status = command.Status;
            _taskRepository.Update(task);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.TaskId;
        }
    }
}
