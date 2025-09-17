using Application.Abstractions;
using Application.Common.Errors;
using Application.Users.Register;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.CreateCollabOrganization
{
    public sealed class CreateCollabOrganizationCommandHandler: IRequestHandler<CreateCollabOrganizationCommand, ErrorOr<Guid>>
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCollabOrganizationCommandHandler(
            IOrganizationRepository organizationRepository,
            IUserRepository userRepository,
            IUserOrganizationRepository userOrganizationRepository,
            IUnitOfWork unitOfWork)
        {
            _organizationRepository = organizationRepository ?? throw new ArgumentNullException(nameof(organizationRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _userOrganizationRepository = userOrganizationRepository ?? throw new ArgumentNullException(nameof(userOrganizationRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<ErrorOr<Guid>> Handle(CreateCollabOrganizationCommand command, CancellationToken cancellationToken)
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

            await _userOrganizationRepository.AddUserToOrganizationAsync(command.OwnerId, org.OrganizationId, UserRole.Owner);

            var ownerEmail = await _userRepository.GetByIdAsync(command.OwnerId);


            if (command.Invites == null || command.Invites.Count == 0)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return org.OrganizationId;
            }

            if (command.Invites.Where(i => i.Email == ownerEmail.Email).Any())
            {
                return Errors.Organizations.UserAlreadyInOrganization;
            }

            // Finalmente se procesan las invitaciones
            foreach (var invite in command.Invites)
            {
                var invitedUser = await _userRepository.GetByEmailAsync(invite.Email);
                if (invitedUser != null)
                {
                    await _userOrganizationRepository.AddUserToOrganizationAsync(invitedUser.UserId, org.OrganizationId, invite.Role);
                } else {
                    return Errors.Users.UserNotFound;
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return org.OrganizationId;
        }
    }
}
