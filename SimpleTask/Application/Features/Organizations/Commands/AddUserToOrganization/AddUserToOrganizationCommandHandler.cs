using Application.Abstractions;
using Application.Common.Errors;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Organizations.AddUserToOrganization
{
    public sealed class AddUserToOrganizationCommandHandler
        : IRequestHandler<AddUserToOrganizationCommand, ErrorOr<bool>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddUserToOrganizationCommandHandler(
            IUserRepository userRepository,
            IOrganizationRepository organizationRepository,
            IUserOrganizationRepository userOrganizationRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _organizationRepository = organizationRepository;
            _userOrganizationRepository = userOrganizationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(AddUserToOrganizationCommand command, CancellationToken cancellationToken)
        {
            // Validar organización
            var org = await _organizationRepository.GetByIdAsync(command.OrganizationId);
            if (org == null || !org.IsActive)
                return Errors.Organizations.NotFound;

            // Validar usuario
            var user = await _userRepository.GetByEmailAsync(command.Email);
            if (user == null || !user.IsActive)
                return Errors.Users.UserNotFound;

            // Validar si ya pertenece
            var alreadyMember = await _userOrganizationRepository.IsUserInOrganizationAsync(user.UserId, org.OrganizationId);
            if (alreadyMember)
                return Errors.Organizations.UserAlreadyInOrganization;

            await _userOrganizationRepository.AddUserToOrganizationAsync(user.UserId, org.OrganizationId, command.Role);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
