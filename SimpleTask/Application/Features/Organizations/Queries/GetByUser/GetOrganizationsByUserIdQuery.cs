using Application.Organizations.DTO;
using ErrorOr;
using MediatR;

namespace Application.Organizations.GetByUserId
{
    public record GetOrganizationsByUserIdQuery(Guid UserId) : IRequest<ErrorOr<IEnumerable<OrganizationDTO>>>;
}
