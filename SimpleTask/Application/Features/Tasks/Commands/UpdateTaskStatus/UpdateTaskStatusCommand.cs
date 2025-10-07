using Domain.Enums;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.UpdateTaskStatus
{
    public record UpdateTaskStatusCommand
    (
        Guid TaskId,
        TaskItemStatus Status
    ) : IRequest<ErrorOr<Guid>>;
}
