using ErrorOr;
using MediatR;
using Application.Tags.DTO;
using Domain.Enums;

namespace Application.Tasks.CreateTask
{
    public record CreateTaskCommand(
        string Title,
        string Description,
        TaskItemStatus Status,
        DateTime? DueDate, // <-- Make it nullable
        Guid CreatedBy,
        Guid? AssignedUserId,
        Guid BoardId,
        List<TagDTO> Tags
    ) : IRequest<ErrorOr<Guid>>;
}
