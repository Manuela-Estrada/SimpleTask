using Application.Abstractions;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.CreatePersonalOrganization
{
    public sealed class CreatePersonalOrganizationCommandHandler : IRequestHandler<CreatePersonalOrganizationCommand, ErrorOr<Guid>>
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePersonalOrganizationCommandHandler(
            IOrganizationRepository organizationRepository,
            IUserOrganizationRepository userOrganizationRepository,
            IUnitOfWork unitOfWork)
        {
            _organizationRepository = organizationRepository ?? throw new ArgumentNullException(nameof(organizationRepository));
            _userOrganizationRepository = userOrganizationRepository ?? throw new ArgumentNullException(nameof(userOrganizationRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<ErrorOr<Guid>> Handle(CreatePersonalOrganizationCommand command, CancellationToken cancellationToken)
        {
            // Primero se crea la organización
            var org = new Organization
            {
                OrganizationId = Guid.NewGuid(),
                Name = command.Name,
                IsActive = true
            };

            await _organizationRepository.AddAsync(org);

            // Luego se asocia el usuario que crea la organización como Owner
            await _userOrganizationRepository.AddUserToOrganizationAsync(command.OwnerId, org.OrganizationId, Domain.Enums.UserRole.Owner);

            // Finalmente se guardan los cambios
            await _unitOfWork.SaveChangesAsync();
            return org.OrganizationId;
        }
    }
}
