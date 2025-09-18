using Application.Tags.DTO;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.DTO
{
    public record TaskDTO(
        Guid TaskId,
        string Title,
        string? Description,
        TaskItemStatus Status,
        DateTime? DueDate,
        Guid CreatedById,
        string CreatedByName,
        Guid? AssignedToId,
        string? AssignedToName,
        Guid BoardId,
        List<TagDTO> Tags
    );
}
