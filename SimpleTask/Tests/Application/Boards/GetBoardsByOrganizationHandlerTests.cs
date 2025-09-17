using Application.Abstractions;
using Application.Boards.DTO;
using Application.Boards.GetByOrganization;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Tests.Application.Boards
{
    public class GetBoardsByOrganizationHandlerTests
    {
        private readonly Mock<IBoardRepository> _boardRepositoryMock;
        private readonly GetBoardsByOrganizationQueryHandler _handler;

        public GetBoardsByOrganizationHandlerTests()
        {
            _boardRepositoryMock = new Mock<IBoardRepository>();
            _handler = new GetBoardsByOrganizationQueryHandler(_boardRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnActiveBoards_WhenOrganizationHasActiveBoards()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var boards = new List<Board>
            {
                new Board { BoardId = Guid.NewGuid(), Name = "Board 1", OrganizationId = orgId, IsActive = true },
                new Board { BoardId = Guid.NewGuid(), Name = "Board 2", OrganizationId = orgId, IsActive = true },
                new Board { BoardId = Guid.NewGuid(), Name = "Board 3", OrganizationId = orgId, IsActive = false }
            };

            _boardRepositoryMock
                .Setup(r => r.GetByOrganizationIdAsync(orgId))
                .ReturnsAsync(boards);

            var query = new GetBoardsByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().HaveCount(2);
            result.Value.Should().ContainEquivalentOf(new BoardDTO(boards[0].BoardId, boards[0].Name, true));
            result.Value.Should().ContainEquivalentOf(new BoardDTO(boards[1].BoardId, boards[1].Name, true));
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenOrganizationHasNoActiveBoards()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var boards = new List<Board>
            {
                new Board { BoardId = Guid.NewGuid(), Name = "Board 1", OrganizationId = orgId, IsActive = false }
            };

            _boardRepositoryMock
                .Setup(r => r.GetByOrganizationIdAsync(orgId))
                .ReturnsAsync(boards);

            var query = new GetBoardsByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenOrganizationHasNoBoards()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var boards = new List<Board>();

            _boardRepositoryMock
                .Setup(r => r.GetByOrganizationIdAsync(orgId))
                .ReturnsAsync(boards);

            var query = new GetBoardsByOrganizationQuery(orgId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }
    }
}
