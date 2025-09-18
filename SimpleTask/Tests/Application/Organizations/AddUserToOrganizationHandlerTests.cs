using Application.Abstractions;
using Application.Common.Errors;
using Application.Organizations.AddUserToOrganization;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;

namespace Tests.Application.Organizations
{
    public class AddUserToOrganizationHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
        private readonly Mock<IUserOrganizationRepository> _userOrganizationRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly AddUserToOrganizationCommandHandler _handler;

        public AddUserToOrganizationHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _organizationRepositoryMock = new Mock<IOrganizationRepository>();
            _userOrganizationRepositoryMock = new Mock<IUserOrganizationRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new AddUserToOrganizationCommandHandler(
                _userRepositoryMock.Object,
                _organizationRepositoryMock.Object,
                _userOrganizationRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenOrganizationNotFound()
        {
            // Arrange
            var command = new AddUserToOrganizationCommand(Guid.NewGuid(), "test@example.com", UserRole.Member);
            _organizationRepositoryMock.Setup(r => r.GetByIdAsync(command.OrganizationId))
                .ReturnsAsync((Organization?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenUserNotFound()
        {
            var org = new Organization { OrganizationId = Guid.NewGuid(), Name = "TestOrg", IsActive = true };
            var command = new AddUserToOrganizationCommand(org.OrganizationId, "test@example.com", UserRole.Member);

            _organizationRepositoryMock.Setup(r => r.GetByIdAsync(org.OrganizationId))
                .ReturnsAsync(org);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(command.Email))
                .ReturnsAsync((User?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.UserNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenUserAlreadyMember()
        {
            var org = new Organization { OrganizationId = Guid.NewGuid(), Name = "TestOrg", IsActive = true };
            var user = new User { UserId = Guid.NewGuid(), Email = "test@example.com", IsActive = true };

            var command = new AddUserToOrganizationCommand(org.OrganizationId, user.Email, UserRole.Member);

            _organizationRepositoryMock.Setup(r => r.GetByIdAsync(org.OrganizationId))
                .ReturnsAsync(org);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);
            _userOrganizationRepositoryMock.Setup(r => r.IsUserInOrganizationAsync(user.UserId, org.OrganizationId))
                .ReturnsAsync(true);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.UserAlreadyInOrganization);
        }

        [Fact]
        public async Task Handle_ShouldAddUserSuccessfully()
        {
            var org = new Organization { OrganizationId = Guid.NewGuid(), Name = "TestOrg", IsActive = true };
            var user = new User { UserId = Guid.NewGuid(), Email = "test@example.com", IsActive = true };

            var command = new AddUserToOrganizationCommand(org.OrganizationId, user.Email, UserRole.Member);

            _organizationRepositoryMock.Setup(r => r.GetByIdAsync(org.OrganizationId))
                .ReturnsAsync(org);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);
            _userOrganizationRepositoryMock.Setup(r => r.IsUserInOrganizationAsync(user.UserId, org.OrganizationId))
                .ReturnsAsync(false);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().BeTrue();

            _userOrganizationRepositoryMock.Verify(r => r.AddUserToOrganizationAsync(user.UserId, org.OrganizationId, UserRole.Member), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
