using Application.Abstractions;
using Application.Common.Errors;
using Application.Users.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetByEmail
{
    public sealed class GetUserByEmailHandler : IRequestHandler<GetUserByEmailQuery, ErrorOr<UserDTO>>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByEmailHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<ErrorOr<UserDTO>> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(query.email);
            if (user == null || !user.IsActive)
            {
                return Errors.Users.UserNotFound;
            }

            var userDto = new UserDTO(
                user.UserId,
                user.Username,
                user.Email,
                user.IsActive
            );

            return userDto;
        }
    }
}
