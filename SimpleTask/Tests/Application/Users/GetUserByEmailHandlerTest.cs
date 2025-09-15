using Application.Abstractions;
using Application.Users.GetByEmail;
using Application.Common.Errors;
using Domain.Modelos;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Application.Users
{
    public class GetUserByEmailQueryHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly GetUserByEmailHandler _handler;

        public GetUserByEmailQueryHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new GetUserByEmailHandler(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnUser_WhenEmailExists()
        {
            // Arrange
            var query = new GetUserByEmailQuery("test@example.com");

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = query.email,
                Username = "testuser",
                PasswordHash = "hashedPassword",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(r => r.GetByEmailAsync(query.email))
                .ReturnsAsync(user);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsError);
            Assert.Equal(user.Email, result.Value.Email);
            Assert.Equal(user.Username, result.Value.Username);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenEmailDoesNotExist()
        {
            // Arrange
            var query = new GetUserByEmailQuery("notfound@example.com");

            _userRepositoryMock
                .Setup(r => r.GetByEmailAsync(query.email))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsError);
            Assert.Contains(Errors.Users.UserNotFound, result.Errors);
        }
    }
}
