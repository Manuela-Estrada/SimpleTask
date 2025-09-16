using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.CreatePersonalOrganization
{
    public record CreatePersonalOrganizationCommand
    (
        Guid OwnerId,
        string Name
    ) : IRequest<ErrorOr<Guid>>;
}
