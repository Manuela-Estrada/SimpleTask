using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Boards.CreateBoard
{
    public record CreateBoardCommand(
        Guid OrganizationId,
        string Name
    ) : IRequest<ErrorOr<Guid>>;
}
