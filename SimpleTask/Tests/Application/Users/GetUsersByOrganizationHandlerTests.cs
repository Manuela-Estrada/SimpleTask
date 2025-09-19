using Application.Users.GetByOrganization;
using Application.Users.DTO;
using Application.Common.Errors;
using Domain.Modelos;
using Domain.Enums;
using FluentAssertions;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;

namespace Tests.Application.Users
{
    public class GetUsersByOrganizationHandlerTests
    {
        private readonly Mock<IUserOrganizationRepository> _userOrganizationRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly GetUsersByOrganizationQueryHandler _handler;

        public GetUsersByOrganizationHandlerTests()
        {
            _userOrganizationRepositoryMock = new Mock<IUserOrganizationRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new GetUsersByOrganizationQueryHandler(
                _userOrganizationRepositoryMock.Object,
                _userRepositoryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnUsers_WhenUsersExistAndAreActive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var userOrgs = new List<UserOrganization>
            {
                new UserOrganization { UserId = userId, OrganizationId = orgId, Role = UserRole.Member }
            };
            var user = new User
            {
                UserId = userId,
                Username = "activeuser",
                Email = "active@example.com",
                IsActive = true
            };

            _userOrganizationRepositoryMock
                .Setup(r => r.GetUsersByOrganizationIdAsync(orgId))
                .ReturnsAsync(userOrgs);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);

            var query = new GetUsersByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEquivalentTo(new List<UserInOrganizationDTO>
            {
                new UserInOrganizationDTO(user.UserId, user.Username, user.Email, UserRole.Member)
            });
        }

        [Fact]
        public async Task Handle_ShouldReturnNoUsersFoundError_WhenNoUserOrgsExist()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            _userOrganizationRepositoryMock
                .Setup(r => r.GetUsersByOrganizationIdAsync(orgId))
                .ReturnsAsync(new List<UserOrganization>());

            var query = new GetUsersByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NoUsersFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyActiveUsers()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var activeUserId = Guid.NewGuid();
            var inactiveUserId = Guid.NewGuid();

            var userOrgs = new List<UserOrganization>
            {
                new UserOrganization { UserId = activeUserId, OrganizationId = orgId, Role = UserRole.Member },
                new UserOrganization { UserId = inactiveUserId, OrganizationId = orgId, Role = UserRole.Member }
            };

            var activeUser = new User
            {
                UserId = activeUserId,
                Username = "activeuser",
                Email = "active@example.com",
                IsActive = true
            };

            var inactiveUser = new User
            {
                UserId = inactiveUserId,
                Username = "inactiveuser",
                Email = "inactive@example.com",
                IsActive = false
            };

            _userOrganizationRepositoryMock
                .Setup(r => r.GetUsersByOrganizationIdAsync(orgId))
                .ReturnsAsync(userOrgs);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(activeUserId))
                .ReturnsAsync(activeUser);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(inactiveUserId))
                .ReturnsAsync(inactiveUser);

            var query = new GetUsersByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().HaveCount(1);
            result.Value[0].UserId.Should().Be(activeUserId);
        }

        [Fact]
        public async Task Handle_ShouldSkipNullUsers()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var userOrgs = new List<UserOrganization>
            {
                new UserOrganization { UserId = userId, OrganizationId = orgId, Role = UserRole.Member }
            };

            _userOrganizationRepositoryMock
                .Setup(r => r.GetUsersByOrganizationIdAsync(orgId))
                .ReturnsAsync(userOrgs);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            var query = new GetUsersByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }
    }
}
