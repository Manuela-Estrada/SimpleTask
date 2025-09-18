using Application.Tasks.DTO;
using Domain.Enums;
using ErrorOr;
using MediatR;

namespace Application.Tasks.GetFiltered
{
    public record GetFilteredTasksQuery(
        Guid BoardId,
        TaskItemStatus Status,      // obligatorio
        Guid? AssignedUserId = null,
        string? TagName = null
    ) : IRequest<ErrorOr<List<TaskDTO>>>;
}
