using Application.Abstractions;
using Application.Common.Errors;
using Application.Organizations.CreateCollabOrganization;
using Application.Organizations.DTO;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;

namespace Tests.Application.Organizations
{
    public class CreateCollabOrganizationHandlerTests
    {
        private readonly Mock<IOrganizationRepository> _organizationRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IUserOrganizationRepository> _userOrgRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreateCollabOrganizationCommandHandler _handler;

        public CreateCollabOrganizationHandlerTests()
        {
            _organizationRepoMock = new Mock<IOrganizationRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _userOrgRepoMock = new Mock<IUserOrganizationRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new CreateCollabOrganizationCommandHandler(
                _organizationRepoMock.Object,
                _userRepoMock.Object,
                _userOrgRepoMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateOrganizationAndAddInvites_WhenAllUsersExist()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var invitedUserId = Guid.NewGuid();

            var command = new CreateCollabOrganizationCommand(
                Name: "Collab Org",
                OwnerId: ownerId,
                Invites: new List<UserInviteDTO>
                {
                    new UserInviteDTO("invite@test.com", UserRole.Member)
                }
            );

            var ownerUser = new User
            {
                UserId = ownerId,
                Email = "owner@test.com",
                Username = "ownerUser",
                PasswordHash = "hash",
                IsActive = true
            };

            var invitedUser = new User
            {
                UserId = invitedUserId,
                Email = "invite@test.com",
                Username = "invitedUser",
                PasswordHash = "hash",
                IsActive = true
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(ownerId))
                .ReturnsAsync(ownerUser);

            _userRepoMock
                .Setup(r => r.GetByEmailAsync("invite@test.com"))
                .ReturnsAsync(invitedUser);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBe(Guid.Empty);

            _organizationRepoMock.Verify(r => r.AddAsync(It.IsAny<Organization>()), Times.Once);
            _userOrgRepoMock.Verify(r => r.AddUserToOrganizationAsync(ownerId, It.IsAny<Guid>(), UserRole.Owner), Times.Once);
            _userOrgRepoMock.Verify(r => r.AddUserToOrganizationAsync(invitedUserId, It.IsAny<Guid>(), UserRole.Member), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenInvitedUserNotFound()
        {
            // Arrange
            var ownerId = Guid.NewGuid();

            var command = new CreateCollabOrganizationCommand(
                Name: "Collab Org",
                OwnerId: ownerId,
                Invites: new List<UserInviteDTO>
                {
                    new UserInviteDTO("notfound@test.com", UserRole.Member)
                }
            );

            var ownerUser = new User
            {
                UserId = ownerId,
                Email = "owner@test.com",
                Username = "ownerUser",
                PasswordHash = "hash",
                IsActive = true
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(ownerId))
                .ReturnsAsync(ownerUser);

            _userRepoMock
                .Setup(r => r.GetByEmailAsync("notfound@test.com"))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.UserNotFound);

            _organizationRepoMock.Verify(r => r.AddAsync(It.IsAny<Organization>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenOwnerIsInInvites()
        {
            // Arrange
            var ownerId = Guid.NewGuid();

            var command = new CreateCollabOrganizationCommand(
                Name: "Collab Org",
                OwnerId: ownerId,
                Invites: new List<UserInviteDTO>
                {
                    new UserInviteDTO("owner@test.com", UserRole.Member)
                }
            );

            var ownerUser = new User
            {
                UserId = ownerId,
                Email = "owner@test.com",
                Username = "ownerUser",
                PasswordHash = "hash",
                IsActive = true
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(ownerId))
                .ReturnsAsync(ownerUser);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.UserAlreadyInOrganization);

            _organizationRepoMock.Verify(r => r.AddAsync(It.IsAny<Organization>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldCreateOrganization_WhenNoInvites()
        {
            // Arrange
            var ownerId = Guid.NewGuid();

            var command = new CreateCollabOrganizationCommand(
                Name: "Collab Org",
                OwnerId: ownerId,
                Invites: new List<UserInviteDTO>()
            );

            var ownerUser = new User
            {
                UserId = ownerId,
                Email = "owner@test.com",
                Username = "ownerUser",
                PasswordHash = "hash",
                IsActive = true
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(ownerId))
                .ReturnsAsync(ownerUser);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBe(Guid.Empty);

            _organizationRepoMock.Verify(r => r.AddAsync(It.IsAny<Organization>()), Times.Once);
            _userOrgRepoMock.Verify(r => r.AddUserToOrganizationAsync(ownerId, It.IsAny<Guid>(), UserRole.Owner), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
