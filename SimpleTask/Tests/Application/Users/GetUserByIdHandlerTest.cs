using Application.Abstractions;
using Application.Users.GetById;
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
    public class GetUserByIdHandlerTest
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly GetUserByIdHandler _handler;

        public GetUserByIdHandlerTest()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new GetUserByIdHandler(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnUser_WhenIdExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var query = new GetUserByIdQuery(userId);

            var user = new User
            {
                UserId = userId,
                Email = "test@example.com",
                Username = "testuser",
                PasswordHash = "hashedPassword",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(query.id))
                .ReturnsAsync(user);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsError);
            Assert.Equal(user.UserId, result.Value.UserId);
            Assert.Equal(user.Email, result.Value.Email);
            Assert.Equal(user.Username, result.Value.Username);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenIdDoesNotExist()
        {
            // Arrange
            var query = new GetUserByIdQuery(Guid.NewGuid());

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(query.id))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsError);
            Assert.Contains(Errors.Users.UserNotFound, result.Errors);
        }
    }
}
