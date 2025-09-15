using Application.Abstractions;
using Application.Users.Register;
using Application.Common.Errors;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Application.Users
{
    public class RegisterUserHandlerTest
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly RegisterUserHandler _handler;

        public RegisterUserHandlerTest()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new RegisterUserHandler(_userRepositoryMock.Object, _passwordHasherMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task HandleAsync_ShouldRegisterUserSuccessfully()
        {
            // Arrange
            var command = new RegisterUserCommand(
                Email: "test@example.com",
                Username: "testuser",
                Password: "Password123!"
            );

            _passwordHasherMock
                .Setup(h => h.Hash(command.Password))
                .Returns("hashedPassword");
            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull("a new Guid must be returned when a user is created");

            _passwordHasherMock.Verify(h => h.Hash(command.Password), Times.Once); // verifica que se haya llamado

            _userRepositoryMock.Verify(r => r.AddAsync(It.Is<User>(u =>
                u.Email == command.Email &&
                u.Username == command.Username &&
                u.PasswordHash == "hashedPassword" &&
                u.IsActive == true
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnError_WhenEmailAlreadyExists()
        {
            // Arrange
            var command = new RegisterUserCommand(
                Email: "test@example.com",
                Username: "testuser",
                Password: "Password123!"
            );

            var existingUser = new User
            {
                UserId = Guid.NewGuid(),
                Email = command.Email,
                Username = "existinguser",
                PasswordHash = "existingHashedPassword",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(r => r.GetByEmailAsync(command.Email))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.DuplicateEmail);

            _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
