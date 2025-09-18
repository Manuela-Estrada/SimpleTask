using Application.Abstractions;
using Application.Tasks.DTO;
using Application.Tasks.GetById;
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
using Application.Tags.DTO;

namespace Tests.Application.Tasks
{
    public class GetTaskByIdHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<ITaskTagRepository> _taskTagRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly GetTaskByIdQueryHandler _handler;

        public GetTaskByIdHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _taskTagRepositoryMock = new Mock<ITaskTagRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new GetTaskByIdQueryHandler(
                _taskRepositoryMock.Object,
                _taskTagRepositoryMock.Object,
                _userRepositoryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnTaskDto_WhenTaskExistsAndIsActive()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var createdById = Guid.NewGuid();
            var assignedToId = Guid.NewGuid();
            var boardId = Guid.NewGuid();

            var task = new TaskItem
            {
                TaskId = taskId,
                Title = "Test Task",
                Description = "Description",
                Status = TaskItemStatus.ToDo,
                DueDate = DateTime.UtcNow.AddDays(1),
                CreatedById = createdById,
                AssignedToId = assignedToId,
                BoardId = boardId,
                IsActive = true
            };

            var createdBy = new User { UserId = createdById, Username = "creator" };
            var assignedTo = new User { UserId = assignedToId, Username = "assignee" };

            var tags = new List<Tag>
            {
                new Tag { Name = "Urgent", Color = TagColor.Red },
                new Tag { Name = "Backend", Color = TagColor.Blue}
            };

            _taskRepositoryMock
                .Setup(r => r.GetByIdAsync(taskId))
                .ReturnsAsync(task);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(createdById))
                .ReturnsAsync(createdBy);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(assignedToId))
                .ReturnsAsync(assignedTo);

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(taskId))
                .ReturnsAsync(tags);

            var query = new GetTaskByIdQuery(taskId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEquivalentTo(new TaskDTO(
                task.TaskId,
                task.Title,
                task.Description,
                task.Status,
                task.DueDate,
                task.CreatedById,
                createdBy.Username,
                task.AssignedToId,
                assignedTo.Username,
                task.BoardId,
                tags.OrderBy(t => t.Name).Select(t => new TagDTO(t.Name, t.Color)).ToList()
            ));
        }

        [Fact]
        public async Task Handle_ShouldReturnTaskNotFoundError_WhenTaskDoesNotExist()
        {
            // Arrange
            var taskId = Guid.NewGuid();

            _taskRepositoryMock
                .Setup(r => r.GetByIdAsync(taskId))
                .ReturnsAsync((TaskItem?)null);

            var query = new GetTaskByIdQuery(taskId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnTaskNotFoundError_WhenTaskIsInactive()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var task = new TaskItem
            {
                TaskId = taskId,
                Title = "Inactive Task",
                Description = "Description",
                Status = TaskItemStatus.Done,
                DueDate = null,
                CreatedById = Guid.NewGuid(),
                AssignedToId = null,
                BoardId = Guid.NewGuid(),
                IsActive = false
            };

            _taskRepositoryMock
                .Setup(r => r.GetByIdAsync(taskId))
                .ReturnsAsync(task);

            var query = new GetTaskByIdQuery(taskId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnTaskDto_WithEmptyAssignedTo_WhenAssignedToIsNull()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var createdById = Guid.NewGuid();
            var boardId = Guid.NewGuid();

            var task = new TaskItem
            {
                TaskId = taskId,
                Title = "No Assignee Task",
                Description = "Description",
                Status = TaskItemStatus.InProgress,
                DueDate = DateTime.UtcNow.AddDays(2),
                CreatedById = createdById,
                AssignedToId = null,
                BoardId = boardId,
                IsActive = true
            };

            var createdBy = new User { UserId = createdById, Username = "creator" };
            var tags = new List<Tag>
            {
                new Tag { Name = "Frontend", Color = TagColor.Purple }
            };

            _taskRepositoryMock
                .Setup(r => r.GetByIdAsync(taskId))
                .ReturnsAsync(task);

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(createdById))
                .ReturnsAsync(createdBy);

            _taskTagRepositoryMock
                .Setup(r => r.GetTagsByTaskIdAsync(taskId))
                .ReturnsAsync(tags);

            var query = new GetTaskByIdQuery(taskId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEquivalentTo(new TaskDTO(
                task.TaskId,
                task.Title,
                task.Description,
                task.Status,
                task.DueDate,
                task.CreatedById,
                createdBy.Username,
                null,
                string.Empty,
                task.BoardId,
                tags.OrderBy(t => t.Name).Select(t => new TagDTO(t.Name, t.Color)).ToList()
            ));
        }
    }
}
