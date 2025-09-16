using Application.Abstractions;
using Application.Organizations.CreatePersonalOrganization;
using Domain.Enums;
using Domain.Modelos;
using FluentAssertions;
using Moq;

namespace Tests.Application.Organizations
{
    public class CreatePersonalOrganizationCommandHandlerTests
    {
        private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
        private readonly Mock<IUserOrganizationRepository> _userOrganizationRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreatePersonalOrganizationCommandHandler _handler;

        public CreatePersonalOrganizationCommandHandlerTests()
        {
            _organizationRepositoryMock = new Mock<IOrganizationRepository>();
            _userOrganizationRepositoryMock = new Mock<IUserOrganizationRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new CreatePersonalOrganizationCommandHandler(
                _organizationRepositoryMock.Object,
                _userOrganizationRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateOrganizationAndAssignOwner_WhenValidCommand()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var command = new CreatePersonalOrganizationCommand(
                Name: "Mi Org Personal",
                OwnerId: ownerId
            );

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty(); // debe devolver un Guid válido

            _organizationRepositoryMock.Verify(
                r => r.AddAsync(It.Is<Organization>(o =>
                    o.Name == command.Name &&
                    o.IsActive == true
                )),
                Times.Once);

            _userOrganizationRepositoryMock.Verify(
                r => r.AddUserToOrganizationAsync(ownerId, result.Value, UserRole.Owner),
                Times.Once);

            _unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}

