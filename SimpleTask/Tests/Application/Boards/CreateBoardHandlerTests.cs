using Application.Abstractions;
using Application.Boards.CreateBoard;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Boards
{
    public class CreateBoardHandlerTests
    {
        private readonly Mock<IBoardRepository> _boardRepositoryMock;
        private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreateBoardCommandHandler _handler;

        public CreateBoardHandlerTests()
        {
            _boardRepositoryMock = new Mock<IBoardRepository>();
            _organizationRepositoryMock = new Mock<IOrganizationRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new CreateBoardCommandHandler(
                _boardRepositoryMock.Object,
                _organizationRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateBoard_WhenOrganizationExistsAndNameIsUnique()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var command = new CreateBoardCommand(orgId, "Board 1");

            var organization = new Organization
            {
                OrganizationId = orgId,
                Name = "Org",
                IsActive = true
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync(organization);

            _boardRepositoryMock
                .Setup(r => r.GetByNameAsync(orgId, "Board 1"))
                .ReturnsAsync((Board?)null);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _boardRepositoryMock.Verify(r => r.AddAsync(It.Is<Board>(b =>
                b.Name == command.Name &&
                b.OrganizationId == orgId &&
                b.IsActive == true
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenOrganizationDoesNotExist()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var command = new CreateBoardCommand(orgId, "Board 1");

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync((Organization?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NotFound);

            _boardRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Board>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenOrganizationIsInactive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var command = new CreateBoardCommand(orgId, "Board 1");

            var organization = new Organization
            {
                OrganizationId = orgId,
                Name = "Org",
                IsActive = false
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync(organization);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NotFound);

            _boardRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Board>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnDuplicateNameError_WhenBoardNameAlreadyExists()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var command = new CreateBoardCommand(orgId, "Board 1");

            var organization = new Organization
            {
                OrganizationId = orgId,
                Name = "Org",
                IsActive = true
            };

            var existingBoard = new Board
            {
                BoardId = Guid.NewGuid(),
                Name = "Board 1",
                OrganizationId = orgId,
                IsActive = true
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync(organization);

            _boardRepositoryMock
                .Setup(r => r.GetByNameAsync(orgId, "Board 1"))
                .ReturnsAsync(existingBoard);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Boards.DuplicateName);

            _boardRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Board>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
