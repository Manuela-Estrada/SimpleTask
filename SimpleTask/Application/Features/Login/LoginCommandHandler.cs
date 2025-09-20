using Application.Abstractions;
using Application.Common.Errors;
using Application.Login;
using ErrorOr;
using Infrastructure.Identity.Tokens;
using MediatR;

namespace Application.Login
{
    public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, ErrorOr<string>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<ErrorOr<string>> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(command.Email);

            if (user == null || !user.IsActive)
            {
                return Errors.Users.UserNotFound;
            }

            if (!_passwordHasher.Verify(command.Password, user.PasswordHash))
            {
                return Errors.Users.InvalidCredentials;
            }

            // Pass required arguments to GenerateToken
            var organizationIds = user.UserOrganizations?.Select(uo => uo.OrganizationId) ?? Enumerable.Empty<Guid>();

            var tokenResult = _jwtTokenGenerator.GenerateToken(
                user.UserId,
                user.Email,
                user.Username,
                organizationIds
            );

            return tokenResult.Token;
        }
    }
}
