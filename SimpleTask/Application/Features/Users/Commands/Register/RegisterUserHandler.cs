using Application.Abstractions;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using Infrastructure.Identity.Tokens;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Common.Errors.Errors;

namespace Application.Users.Register
{
    public sealed class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ErrorOr<string>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public RegisterUserHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _jwtTokenGenerator = jwtTokenGenerator ?? throw new ArgumentNullException(nameof(jwtTokenGenerator));
        }

        public async Task<ErrorOr<string>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(command.Email);
            if (existingUser != null)
            {
                return Errors.Users.DuplicateEmail;
            }

            var hashedPassword = _passwordHasher.Hash(command.Password);

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = command.Email,
                Username = command.Username,
                PasswordHash = hashedPassword,
                IsActive = true
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
