using Application.Abstractions;
using Application.Boards.DTO;
using Application.Boards.GetByName;
using Application.Common.Errors;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using Xunit;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tests.Application.Boards
{
    public class GetBoardByNameHandlerTest
    {
        private readonly Mock<IBoardRepository> _boardRepositoryMock;
        private readonly GetBoardByNameQueryHandler _handler;

        public GetBoardByNameHandlerTest()
        {
            _boardRepositoryMock = new Mock<IBoardRepository>();
            _handler = new GetBoardByNameQueryHandler(_boardRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnBoardDto_WhenBoardExistsAndIsActive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var board = new Board
            {
                BoardId = Guid.NewGuid(),
                Name = "Board 1",
                OrganizationId = orgId,
                IsActive = true
            };

            _boardRepositoryMock
                .Setup(r => r.GetByNameAsync(orgId, "Board 1"))
                .ReturnsAsync(board);

            var query = new GetBoardByNameQuery(orgId, "Board 1");

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEquivalentTo(new BoardDTO(board.BoardId, board.Name, board.IsActive));
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenBoardDoesNotExist()
        {
            // Arrange
            var orgId = Guid.NewGuid();

            _boardRepositoryMock
                .Setup(r => r.GetByNameAsync(orgId, "Board 1"))
                .ReturnsAsync((Board?)null);

            var query = new GetBoardByNameQuery(orgId, "Board 1");

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Boards.NotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenBoardIsInactive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var board = new Board
            {
                BoardId = Guid.NewGuid(),
                Name = "Board 1",
                OrganizationId = orgId,
                IsActive = false
            };

            _boardRepositoryMock
                .Setup(r => r.GetByNameAsync(orgId, "Board 1"))
                .ReturnsAsync(board);

            var query = new GetBoardByNameQuery(orgId, "Board 1");

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Boards.NotFound);
        }
    }
}
