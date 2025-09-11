using Application.Abstractions;
using Domain.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Register
{
    public sealed class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository ?? throw new ArgumentException(nameof(userRepository));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        }

        public async Task<Guid> HandleAsync(RegisterUserCommand command)
        {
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
            
            return user.UserId;
        }
    }
}
