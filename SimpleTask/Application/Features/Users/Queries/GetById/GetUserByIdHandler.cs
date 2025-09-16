using Application.Abstractions;
using Application.Users.DTO;
using Application.Common.Errors;
using Application.Users.GetByEmail;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetById
{
    public sealed class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, ErrorOr<UserDTO>>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<ErrorOr<UserDTO>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(query.id);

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
