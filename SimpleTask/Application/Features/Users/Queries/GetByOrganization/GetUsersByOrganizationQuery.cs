using Application.Users.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;

namespace Application.Users.GetByOrganization
{
    public record GetUsersByOrganizationQuery(Guid OrganizationId)
        : IRequest<ErrorOr<List<UserInOrganizationDTO>>>;
}
