using Application.Abstractions;
using Application.Common.Errors;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetByEmail
{
    public sealed class GetUserByEmailHandler : IRequestHandler<GetUserByEmailQuery, ErrorOr<GetUserByEmailDTO>>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByEmailHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<ErrorOr<GetUserByEmailDTO>> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(query.email);
            if (user == null)
            {
                return Errors.Users.UserNotFound;
            }

            var userDto = new GetUserByEmailDTO(
                user.UserId,
                user.Username,
                user.Email
            );

            return userDto;
        }
    }
}
