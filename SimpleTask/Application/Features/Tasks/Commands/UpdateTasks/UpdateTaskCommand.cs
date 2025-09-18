using Application.Tags.DTO;
using Domain.Enums;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.UpdateTasks
{
    public record UpdateTaskCommand(
        Guid TaskId,
        string Title,
        string Description,
        TaskItemStatus Status,
        DateTime? DueDate,
        Guid? AssignedUserId,
        Guid BoardId,
        List<TagDTO>? Tags
    ) : IRequest<ErrorOr<Guid>>;

}
