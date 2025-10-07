using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Tasks.UpdateTaskStatus;
using Domain.Enums;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using Moq;
using Xunit;

namespace Tests.Application.Tasks
{
    public class UpdateTaskStatusHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateTaskStatusCommandHandler _handler;

        public UpdateTaskStatusHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new UpdateTaskStatusCommandHandler(_taskRepositoryMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_TaskNotFound_ReturnsTaskNotFoundError()
        {
            // Arrange
            var command = new UpdateTaskStatusCommand(Guid.NewGuid(), TaskItemStatus.InProgress);
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId))
                .ReturnsAsync((TaskItem?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsError);
            Assert.Contains(Errors.Tasks.TaskNotFound, result.Errors);
        }

        [Fact]
        public async Task Handle_TaskNotActive_ReturnsTaskNotFoundError()
        {
            // Arrange
            var task = new TaskItem { TaskId = Guid.NewGuid(), IsActive = false };
            var command = new UpdateTaskStatusCommand(task.TaskId, TaskItemStatus.InProgress);
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId))
                .ReturnsAsync(task);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsError);
            Assert.Contains(Errors.Tasks.TaskNotFound, result.Errors);
        }

        [Fact]
        public async Task Handle_TaskAlreadyCompleted_ReturnsTaskAlreadyCompletedError()
        {
            // Arrange
            var task = new TaskItem { TaskId = Guid.NewGuid(), IsActive = true, Status = TaskItemStatus.Done };
            var command = new UpdateTaskStatusCommand(task.TaskId, TaskItemStatus.InProgress);
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId))
                .ReturnsAsync(task);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsError);
            Assert.Contains(Errors.Tasks.TaskAlreadyCompleted, result.Errors);
        }

        [Fact]
        public async Task Handle_ValidRequest_UpdatesStatusAndReturnsTaskId()
        {
            // Arrange
            var task = new TaskItem { TaskId = Guid.NewGuid(), IsActive = true, Status = TaskItemStatus.InProgress };
            var command = new UpdateTaskStatusCommand(task.TaskId, TaskItemStatus.Done);
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId))
                .ReturnsAsync(task);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsError);
            Assert.Equal(task.TaskId, result.Value);
            _taskRepositoryMock.Verify(r => r.Update(task), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal(TaskItemStatus.Done, task.Status);
        }
    }
}
