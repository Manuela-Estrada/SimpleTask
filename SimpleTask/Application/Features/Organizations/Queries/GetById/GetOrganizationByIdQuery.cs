using Application.Organizations.DTO;
using ErrorOr;
using MediatR;

namespace Application.Organizations.GetById
{
    public record GetOrganizationByIdQuery(Guid OrganizationId) : IRequest<ErrorOr<OrganizationDTO>>;
}
