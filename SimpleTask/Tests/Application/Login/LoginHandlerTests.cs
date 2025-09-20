using Application.Abstractions;
using Application.Common.Errors;
using Application.Login;
using Domain.Modelos;
using ErrorOr;
using Infrastructure.Identity.Tokens;
using Moq;
using Xunit;
using FluentAssertions;

namespace Tests.Application.Login
{
    public class LoginHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock;
        private readonly LoginCommandHandler _handler;

        public LoginHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();

            _handler = new LoginCommandHandler(
                _userRepositoryMock.Object,
                _passwordHasherMock.Object,
                _jwtTokenGeneratorMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenUserDoesNotExist()
        {
            // Arrange
            var command = new LoginCommand("test@example.com", "password");
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(command.Email))
                .ReturnsAsync((User)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.UserNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenPasswordIsInvalid()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com",
                Username = "test",
                PasswordHash = "hashed",
                IsActive = true
            };

            var command = new LoginCommand(user.Email, "wrongpassword");

            _userRepositoryMock.Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            _passwordHasherMock.Setup(h => h.Verify(command.Password, user.PasswordHash))
                .Returns(false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.InvalidCredentials);
        }

        [Fact]
        public async Task Handle_ShouldReturnToken_WhenLoginIsSuccessful()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com",
                Username = "test",
                PasswordHash = "hashed",
                IsActive = true,
                UserOrganizations = new List<UserOrganization>
                {
                    new UserOrganization { OrganizationId = Guid.NewGuid(), UserId = Guid.NewGuid() }
                }
            };

            var command = new LoginCommand(user.Email, "password");

            _userRepositoryMock.Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            _passwordHasherMock.Setup(h => h.Verify(command.Password, user.PasswordHash))
                .Returns(true);

            var expectedToken = new TokenResult("fake-jwt-token", DateTime.UtcNow.AddMinutes(60));

            _jwtTokenGeneratorMock.Setup(t => t.GenerateToken(
                user.UserId,
                user.Email,
                user.Username,
                It.IsAny<IEnumerable<Guid>>()))
                .Returns(expectedToken);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().Be(expectedToken.Token);
        }
    }
}
