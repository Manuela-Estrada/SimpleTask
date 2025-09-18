using Application.Abstractions;
using Application.Tags.DTO;
using Application.Tags.GetByBoard;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;

namespace Tests.Application.Tags
{
    public class GetTagsByBoardQueryHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<ITaskTagRepository> _taskTagRepositoryMock;
        private readonly GetTagsByBoardQueryHandler _handler;

        public GetTagsByBoardQueryHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _taskTagRepositoryMock = new Mock<ITaskTagRepository>();
            _handler = new GetTagsByBoardQueryHandler(
                _taskRepositoryMock.Object,
                _taskTagRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFound_WhenBoardHasNoTasks()
        {
            // Arrange
            var query = new GetTagsByBoardQuery(Guid.NewGuid());

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAsync(query.BoardId))
                .ReturnsAsync(new List<TaskItem>()); // board sin tareas

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Code.Should().Be("Board.NotFound");
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenTasksHaveNoTags()
        {
            // Arrange
            var query = new GetTagsByBoardQuery(Guid.NewGuid());
            var task = new TaskItem { TaskId = Guid.NewGuid(), BoardId = query.BoardId, IsActive = true };

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAsync(query.BoardId))
                .ReturnsAsync(new List<TaskItem> { task });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(task.TaskId))
                .ReturnsAsync(new List<Tag>()); // sin tags

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldReturnDistinctTags_WhenTasksHaveTags()
        {
            // Arrange
            var query = new GetTagsByBoardQuery(Guid.NewGuid());

            var task1 = new TaskItem { TaskId = Guid.NewGuid(), BoardId = query.BoardId, IsActive = true };
            var task2 = new TaskItem { TaskId = Guid.NewGuid(), BoardId = query.BoardId, IsActive = true };

            var tag1 = new Tag { TagId = Guid.NewGuid(), Name = "Urgent", Color = TagColor.Red };
            var tag2 = new Tag { TagId = Guid.NewGuid(), Name = "Backend", Color = TagColor.Blue };

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAsync(query.BoardId))
                .ReturnsAsync(new List<TaskItem> { task1, task2 });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(task1.TaskId))
                .ReturnsAsync(new List<Tag> { tag1 });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(task2.TaskId))
                .ReturnsAsync(new List<Tag> { tag1, tag2 }); // nota: tag1 repetido

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().HaveCount(2); // sin duplicados
            result.Value.Should().ContainEquivalentOf(new TagDTO(tag1.Name, tag1.Color));
            result.Value.Should().ContainEquivalentOf(new TagDTO(tag2.Name, tag2.Color));
        }
    }
}
