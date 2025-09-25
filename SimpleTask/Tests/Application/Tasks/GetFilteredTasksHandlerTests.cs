using Application.Abstractions;
using Application.Tasks.DTO;
using Application.Tasks.GetFiltered;
using Domain.Enums;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Tasks
{
    public class GetFilteredTasksHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<ITaskTagRepository> _taskTagRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly GetFilteredTasksQueryHandler _handler;

        public GetFilteredTasksHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _taskTagRepositoryMock = new Mock<ITaskTagRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();

            _handler = new GetFilteredTasksQueryHandler(
                _taskRepositoryMock.Object,
                _taskTagRepositoryMock.Object,
                _userRepositoryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnTasksFilteredByStatus()
        {
            // Arrange
            var boardId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var task = new TaskItem
            {
                TaskId = Guid.NewGuid(),
                Title = "Test Task",
                Description = "Desc",
                Status = TaskItemStatus.ToDo,
                BoardId = boardId,
                CreatedById = userId,
                IsActive = true
            };

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAndStatusAsync(boardId, TaskItemStatus.ToDo))
                .ReturnsAsync(new List<TaskItem> { task });

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, Username = "Creator" });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(task.TaskId))
                .ReturnsAsync(new List<Tag>());

            var query = new GetFilteredTasksQuery(boardId, TaskItemStatus.ToDo, null, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().ContainSingle()
                .Which.CreatedByName.Should().Be("Creator");
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoTasksFound()
        {
            var boardId = Guid.NewGuid();

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAndStatusAsync(boardId, TaskItemStatus.InProgress))
                .ReturnsAsync(new List<TaskItem>());

            var query = new GetFilteredTasksQuery(boardId, TaskItemStatus.InProgress, null, null);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldFilterByAssignedUser()
        {
            var boardId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();
            var assignedUserId = Guid.NewGuid();

            var task = new TaskItem
            {
                TaskId = Guid.NewGuid(),
                Title = "Assigned Task",
                Status = TaskItemStatus.ToDo,
                BoardId = boardId,
                AssignedToId = assignedUserId,
                CreatedById = creatorId,
                IsActive = true
            };

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAndStatusAsync(boardId, TaskItemStatus.ToDo))
                .ReturnsAsync(new List<TaskItem> { task });

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(creatorId))
                .ReturnsAsync(new User { UserId = creatorId, Username = "Creator" });

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(assignedUserId))
                .ReturnsAsync(new User { UserId = assignedUserId, Username = "AssignedUser" });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(task.TaskId))
                .ReturnsAsync(new List<Tag>());

            var query = new GetFilteredTasksQuery(boardId, TaskItemStatus.ToDo, assignedUserId, null);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().ContainSingle()
                .Which.AssignedToName.Should().Be("AssignedUser");
        }

        [Fact]
        public async Task Handle_ShouldFilterByTagName()
        {
            var boardId = Guid.NewGuid();
            var taskId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();

            var task = new TaskItem
            {
                TaskId = taskId,
                Title = "Tagged Task",
                Status = TaskItemStatus.ToDo,
                BoardId = boardId,
                CreatedById = creatorId,
                IsActive = true
            };

            var tag = new Tag { TagId = Guid.NewGuid(), Name = "Urgent", Color = TagColor.Red };

            _taskRepositoryMock
                .Setup(r => r.GetByBoardIdAndStatusAsync(boardId, TaskItemStatus.ToDo))
                .ReturnsAsync(new List<TaskItem> { task });

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(creatorId))
                .ReturnsAsync(new User { UserId = creatorId, Username = "Creator" });

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(taskId))
                .ReturnsAsync(new List<Tag> { tag });

            var query = new GetFilteredTasksQuery(boardId, TaskItemStatus.ToDo, null, "Urgent");

            var result = await _handler.Handle(query, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().ContainSingle()
                .Which.Tags.Should().Contain(t => t.Name == "Urgent");
        }
    }
}
