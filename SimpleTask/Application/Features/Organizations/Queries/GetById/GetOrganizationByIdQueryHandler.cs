using Application.Abstractions;
using Application.Common.Errors;
using Application.Organizations.DTO;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Organizations.GetById
{
    public sealed class GetOrganizationByIdQueryHandler : IRequestHandler<GetOrganizationByIdQuery, ErrorOr<OrganizationDTO>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public GetOrganizationByIdQueryHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository ?? throw new ArgumentNullException(nameof(organizationRepository));
        }

        public async Task<ErrorOr<OrganizationDTO>> Handle(GetOrganizationByIdQuery query, CancellationToken cancellationToken)
        {
            var org = await _organizationRepository.GetByIdAsync(query.OrganizationId);

            if (org is null || !org.IsActive)
            {
                return Errors.Organizations.NotFound;
            }

            return new OrganizationDTO(
                org.OrganizationId,
                org.Name,
                org.IsActive
            );
        }
    }
}
