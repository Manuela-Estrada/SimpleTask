using Application.Abstractions;
using Application.Common.Errors;
using Application.Organizations.DTO;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Organizations.GetByUserId
{
    public sealed class GetOrganizationsByUserIdQueryHandler : IRequestHandler<GetOrganizationsByUserIdQuery, ErrorOr<IEnumerable<OrganizationDTO>>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public GetOrganizationsByUserIdQueryHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository ?? throw new ArgumentNullException(nameof(organizationRepository));
        }

        public async Task<ErrorOr<IEnumerable<OrganizationDTO>>> Handle(GetOrganizationsByUserIdQuery query, CancellationToken cancellationToken)
        {
            var orgs = await _organizationRepository.GetByUserId(query.UserId);

            var activeOrgs = orgs
            .Where(o => o.IsActive)
            .Select(o => new OrganizationDTO
            (
                o.OrganizationId,
                o.Name,
                o.IsActive
            ))
            .ToList();

            return activeOrgs;
        }
    }
}
