using Application.Abstractions;
using Application.Common.Errors;
using Application.Tasks.UpdateTasks;
using Application.Tags.DTO;
using Domain.Enums;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Tasks
{
    public class UpdateTaskCommandHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<ITagRepository> _tagRepositoryMock;
        private readonly Mock<ITaskTagRepository> _taskTagRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IUserOrganizationRepository> _userOrganizationRepositoryMock;
        private readonly Mock<IBoardRepository> _boardRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateTaskCommandHandler _handler;

        public UpdateTaskCommandHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _tagRepositoryMock = new Mock<ITagRepository>();
            _taskTagRepositoryMock = new Mock<ITaskTagRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _userOrganizationRepositoryMock = new Mock<IUserOrganizationRepository>();
            _boardRepositoryMock = new Mock<IBoardRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new UpdateTaskCommandHandler(
                _taskRepositoryMock.Object,
                _tagRepositoryMock.Object,
                _taskTagRepositoryMock.Object,
                _userRepositoryMock.Object,
                _userOrganizationRepositoryMock.Object,
                _boardRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenTaskNotFoundOrInactive()
        {
            var command = new UpdateTaskCommand(
                TaskId: Guid.NewGuid(),
                Title: "Title",
                Description: "Desc",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                AssignedUserId: Guid.NewGuid(),
                BoardId: Guid.NewGuid(),
                Tags: new List<TagDTO>()
            );

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(command.TaskId)).ReturnsAsync((TaskItem?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenTaskIsCompleted()
        {
            var taskId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Title",
                Description: "Desc",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                AssignedUserId: Guid.NewGuid(),
                BoardId: Guid.NewGuid(),
                Tags: new List<TagDTO>()
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.Done };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.TaskAlreadyCompleted);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenBoardNotFoundOrInactive()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Title",
                Description: "Desc",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                AssignedUserId: Guid.NewGuid(),
                BoardId: boardId,
                Tags: new List<TagDTO>()
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync((Board?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Boards.NotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenAssignedUserNotFoundOrInactive()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var assignedId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Title",
                Description: "Desc",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                AssignedUserId: assignedId,
                BoardId: boardId,
                Tags: new List<TagDTO>()
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(assignedId)).ReturnsAsync((User?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.UserNotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenAssignedUserIsNotMember()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var assignedId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Title",
                Description: "Desc",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                AssignedUserId: assignedId,
                BoardId: boardId,
                Tags: new List<TagDTO>()
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };
            var user = new User { UserId = assignedId, IsActive = true };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(assignedId)).ReturnsAsync(user);
            _userOrganizationRepositoryMock.Setup(r => r.IsUserInOrganizationAsync(assignedId, orgId)).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.UserIsNotMember);
        }

        [Fact]
        public async Task Handle_ShouldUpdateTaskAndRemoveAllTags_WhenTagsIsNull()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var existingTags = new List<Tag>
            {
                new Tag { TagId = Guid.NewGuid(), Name = "Tag1", Color = TagColor.Green },
                new Tag { TagId = Guid.NewGuid(), Name = "Tag2", Color = TagColor.Gray }
            };
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Updated Title",
                Description: "Updated Desc",
                Status: TaskItemStatus.InProgress,
                DueDate: null,
                AssignedUserId: null,
                BoardId: boardId,
                Tags: null // No tags provided
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _taskTagRepositoryMock.Setup(r => r.GetTagsByTaskIdAsync(taskId)).ReturnsAsync(existingTags);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().Be(taskId);
            foreach (var tag in existingTags)
            {
                _taskTagRepositoryMock.Verify(r => r.RemoveAsync(taskId, tag.TagId), Times.Once);
            }
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldUpdateTaskAndRemoveAllTags_WhenTagsIsEmpty()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var existingTags = new List<Tag>
            {
                new Tag { TagId = Guid.NewGuid(), Name = "Tag1", Color = TagColor.Green },
                new Tag { TagId = Guid.NewGuid(), Name = "Tag2", Color = TagColor.Gray }
            };
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Updated Title",
                Description: "Updated Desc",
                Status: TaskItemStatus.InProgress,
                DueDate: null,
                AssignedUserId: null,
                BoardId: boardId,
                Tags: new List<TagDTO>() // Empty tags list
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _taskTagRepositoryMock.Setup(r => r.GetTagsByTaskIdAsync(taskId)).ReturnsAsync(existingTags);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().Be(taskId);
            foreach (var tag in existingTags)
            {
                _taskTagRepositoryMock.Verify(r => r.RemoveAsync(taskId, tag.TagId), Times.Once);
            }
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldUpdateTask_WhenAssignedUserIsNullAndNoExistingTags()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Updated Title",
                Description: "Updated Desc",
                Status: TaskItemStatus.InProgress,
                DueDate: null,
                AssignedUserId: null,
                BoardId: boardId,
                Tags: new List<TagDTO>()
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _taskTagRepositoryMock.Setup(r => r.GetTagsByTaskIdAsync(taskId)).ReturnsAsync(new List<Tag>());

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().Be(taskId);
            _taskRepositoryMock.Verify(r => r.GetByIdAsync(taskId), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldUpdateTaskAndTags_WhenTagsAreProvided()
        {
            var taskId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var orgId = Guid.NewGuid();
            var assignedId = Guid.NewGuid();
            var command = new UpdateTaskCommand(
                TaskId: taskId,
                Title: "Updated Title",
                Description: "Updated Desc",
                Status: TaskItemStatus.InProgress,
                DueDate: DateTime.UtcNow.AddDays(2),
                AssignedUserId: assignedId,
                BoardId: boardId,
                Tags: new List<TagDTO> { new TagDTO("Tag1", TagColor.Green) }
            );

            var task = new TaskItem { TaskId = taskId, IsActive = true, Status = TaskItemStatus.ToDo };
            var board = new Board { BoardId = boardId, IsActive = true, OrganizationId = orgId };
            var user = new User { UserId = assignedId, IsActive = true };
            var existingTags = new List<Tag>();

            _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _boardRepositoryMock.Setup(r => r.GetByIdAsync(boardId)).ReturnsAsync(board);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(assignedId)).ReturnsAsync(user);
            _userOrganizationRepositoryMock.Setup(r => r.IsUserInOrganizationAsync(assignedId, orgId)).ReturnsAsync(true);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _taskTagRepositoryMock.Setup(r => r.GetTagsByTaskIdAsync(taskId)).ReturnsAsync(existingTags);
            _tagRepositoryMock.Setup(r => r.GetByNameAsync("Tag1")).ReturnsAsync((Tag?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsError.Should().BeFalse();
            result.Value.Should().Be(taskId);
            _tagRepositoryMock.Verify(r => r.AddAsync(It.Is<Tag>(t => t.Name == "Tag1" && t.Color == TagColor.Green)), Times.Once);
            _taskTagRepositoryMock.Verify(r => r.AddAsync(taskId, It.IsAny<Guid>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
