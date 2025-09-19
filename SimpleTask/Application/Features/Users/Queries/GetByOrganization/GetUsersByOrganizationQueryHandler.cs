using Application.Abstractions;
using Application.Common.Errors;
using Application.Users.DTO;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Users.GetByOrganization
{
    public sealed class GetUsersByOrganizationQueryHandler
        : IRequestHandler<GetUsersByOrganizationQuery, ErrorOr<List<UserInOrganizationDTO>>>
    {
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUserRepository _userRepository;

        public GetUsersByOrganizationQueryHandler(
            IUserOrganizationRepository userOrganizationRepository,
            IUserRepository userRepository)
        {
            _userOrganizationRepository = userOrganizationRepository;
            _userRepository = userRepository;
        }

        public async Task<ErrorOr<List<UserInOrganizationDTO>>> Handle(GetUsersByOrganizationQuery query, CancellationToken cancellationToken)
        {
            var userOrgs = await _userOrganizationRepository.GetUsersByOrganizationIdAsync(query.OrganizationId);

            if (!userOrgs.Any())
            {
                return Errors.Organizations.NoUsersFound;
            }

            var users = new List<UserInOrganizationDTO>();

            foreach (var userOrg in userOrgs)
            {
                var user = await _userRepository.GetByIdAsync(userOrg.UserId);
                if (user != null && user.IsActive)
                {
                    users.Add(new UserInOrganizationDTO(
                        user.UserId,
                        user.Username,
                        user.Email,
                        userOrg.Role
                    ));
                }
            }

            return users;
        }
    }
}
