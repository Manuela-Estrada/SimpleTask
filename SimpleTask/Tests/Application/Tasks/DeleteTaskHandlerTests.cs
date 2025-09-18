using Application.Abstractions;
using Application.Common.Errors;
using Application.Tasks.DeleteTasks;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Tasks
{
    public class DeleteTaskHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly DeleteTaskCommandHandler _handler;

        public DeleteTaskHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new DeleteTaskCommandHandler(_taskRepositoryMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenTaskNotFound()
        {
            // Arrange
            var command = new DeleteTaskCommand(TaskId: Guid.NewGuid());
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId)).ReturnsAsync((TaskItem?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskNotFound);
            _taskRepositoryMock.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenTaskIsInactive()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var command = new DeleteTaskCommand(TaskId: taskId);
            var inactiveTask = new TaskItem { TaskId = taskId, IsActive = false };
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(inactiveTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskNotFound);
            _taskRepositoryMock.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldSoftDeleteTask_WhenTaskIsActive()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var command = new DeleteTaskCommand(TaskId: taskId);
            var activeTask = new TaskItem { TaskId = taskId, IsActive = true };
            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(activeTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().Be(taskId);
            activeTask.IsActive.Should().BeFalse();
            _taskRepositoryMock.Verify(r => r.Update(activeTask), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
