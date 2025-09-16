using Application.Organizations.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.CreateCollabOrganization
{
    public record CreateCollabOrganizationCommand
    (
        Guid OwnerId,
        string Name,
        List<UserInviteDTO> Invites
    ): IRequest<ErrorOr<Guid>>;
}
