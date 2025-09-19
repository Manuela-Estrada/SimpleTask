using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tasks.DeleteTasks
{
    public record DeleteTaskCommand
    (
        Guid TaskId,
        Guid RequestingUserId
    ) : IRequest<ErrorOr<Guid>>;
}
