using Application.Abstractions;
using ErrorOr;
using Application.Common.Errors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.DeleteTasks
{
    public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, ErrorOr<Guid>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(DeleteTaskCommand command, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task is null || !task.IsActive)
            {
                return Errors.Tasks.TaskNotFound;
            }

            if (task.CreatedById != command.RequestingUserId)
            {
                return Errors.Tasks.UnauthorizedDelete;
            }

            // Soft delete: marcar la tarea como inactiva
            task.IsActive = false;
            _taskRepository.Update(task);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return task.TaskId;
        }
    }
}
