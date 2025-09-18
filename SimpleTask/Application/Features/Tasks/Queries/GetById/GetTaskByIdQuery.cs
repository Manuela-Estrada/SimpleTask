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
    public record GetTaskByIdQuery(Guid TaskId) : IRequest<ErrorOr<TaskDTO>>;
}
