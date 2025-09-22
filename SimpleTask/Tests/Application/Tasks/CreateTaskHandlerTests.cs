using Application.Abstractions;
using Application.Common.Errors;
using Application.Tags.DTO;
using Application.Tasks.CreateTask;
using Domain.Enums;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using static Application.Common.Errors.Errors;

namespace Tests.Application.Tasks
{
    public class CreateTaskHandlerTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly Mock<ITagRepository> _tagRepositoryMock;
        private readonly Mock<ITaskTagRepository> _taskTagRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IUserOrganizationRepository> _userOrganizationRepositoryMock;
        private readonly Mock<IBoardRepository> _boardRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreateTaskCommandHandler _handler;

        public CreateTaskHandlerTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _tagRepositoryMock = new Mock<ITagRepository>();
            _taskTagRepositoryMock = new Mock<ITaskTagRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _userOrganizationRepositoryMock = new Mock<IUserOrganizationRepository>();
            _boardRepositoryMock = new Mock<IBoardRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new CreateTaskCommandHandler(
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
        public async Task Handle_ShouldCreateTask_WhenValidCommandWithoutTags()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Test Task",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: null // No tags provided
            );

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _taskRepositoryMock.Verify(r => r.AddAsync(It.Is<TaskItem>(t =>
                t.Title == command.Title &&
                t.Description == command.Description &&
                t.Status == command.Status &&
                t.DueDate == command.DueDate &&
                t.CreatedById == command.CreatedBy &&
                t.AssignedToId == command.AssignedUserId &&
                t.BoardId == command.BoardId &&
                t.IsActive == true
            )), Times.Once);

            _tagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
            _taskTagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCreateTask_WhenValidCommandWithEmptyTags()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Test Task",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: new List<TagDTO>() // Empty tags list
            );

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _taskRepositoryMock.Verify(r => r.AddAsync(It.Is<TaskItem>(t =>
                t.Title == command.Title &&
                t.Description == command.Description &&
                t.Status == command.Status &&
                t.DueDate == command.DueDate &&
                t.CreatedById == command.CreatedBy &&
                t.AssignedToId == command.AssignedUserId &&
                t.BoardId == command.BoardId &&
                t.IsActive == true
            )), Times.Once);

            _tagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
            _taskTagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCreateTaskAndTags_WhenTagsAreNew()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task with tags",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(2),
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: new List<TagDTO>
                {
                    new TagDTO("Tag1", TagColor.Gray),
                    new TagDTO("Tag2", TagColor.Green)
                }
            );

            _tagRepositoryMock
                .Setup(r => r.GetByNameAsync("Tag1"))
                .ReturnsAsync((Tag?)null);
            _tagRepositoryMock
                .Setup(r => r.GetByNameAsync("Tag2"))
                .ReturnsAsync((Tag?)null);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _tagRepositoryMock.Verify(r => r.AddAsync(It.Is<Tag>(t => t.Name == "Tag1" && t.Color == TagColor.Gray)), Times.Once);
            _tagRepositoryMock.Verify(r => r.AddAsync(It.Is<Tag>(t => t.Name == "Tag2" && t.Color == TagColor.Green)), Times.Once);
            _taskTagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Exactly(2));
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCreateTaskAndLinkExistingTags_WhenTagsExist()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task with existing tags",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(3),
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: new List<TagDTO>
                {
                    new TagDTO("Tag1", TagColor.Purple)
                }
            );

            var existingTag = new Tag
            {
                TagId = Guid.NewGuid(),
                Name = "Tag1",
                Color = TagColor.Purple
            };

            _tagRepositoryMock
                .Setup(r => r.GetByNameAsync("Tag1"))
                .ReturnsAsync(existingTag);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _tagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
            _taskTagRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Guid>(), existingTag.TagId), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenAssignedUserIsNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(Guid.Empty))
                .ReturnsAsync((User?)null);

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            // Ensure creator is a member of the organization
            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task without assigned user",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: Guid.Empty,
                BoardId: boardId,
                Tags: null
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Users.UserNotFound);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenBoardIsNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync((Board?)null);

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task with missing board",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: null
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Boards.NotFound);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenAssignedUserIsNotMemberOfOrganization()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var assignedUserId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            // Creator exists and is active
            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(creatorId))
                .ReturnsAsync(new User { UserId = creatorId, IsActive = true });

            // Assigned user exists and is active
            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(assignedUserId))
                .ReturnsAsync(new User { UserId = assignedUserId, IsActive = true });

            // Board exists and is active
            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            // Creator is a member of the organization
            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(creatorId, organizationId))
                .ReturnsAsync(true);

            // Assigned user is NOT a member of the organization
            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(assignedUserId, organizationId))
                .ReturnsAsync(false);

            var command = new CreateTaskCommand(
                Title: "Task with non-member assigned user",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: creatorId,
                AssignedUserId: assignedUserId,
                BoardId: boardId,
                Tags: null
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.UserIsNotMember);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldCreateTask_WhenDueDateIsNull()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task without due date",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: null,
                CreatedBy: userId,
                AssignedUserId: userId,
                BoardId: boardId,
                Tags: null
            );

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _taskRepositoryMock.Verify(r => r.AddAsync(It.Is<TaskItem>(t =>
                t.DueDate == null
            )), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCreateTask_WhenAssignedUserIsNull()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            // Add this setup to ensure the creator is a member of the organization
            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(true);

            var command = new CreateTaskCommand(
                Title: "Task without assigned user",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: null,
                BoardId: boardId,
                Tags: null
            );

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().NotBeEmpty();

            _taskRepositoryMock.Verify(r => r.AddAsync(It.Is<TaskItem>(t =>
                t.AssignedToId == null
            )), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenCreatorIsNotMemberOfOrganization()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var boardId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(new User { UserId = userId, IsActive = true });

            _boardRepositoryMock
                .Setup(r => r.GetByIdAsync(boardId))
                .ReturnsAsync(new Board { BoardId = boardId, IsActive = true, OrganizationId = organizationId });

            _userOrganizationRepositoryMock
                .Setup(r => r.IsUserInOrganizationAsync(userId, organizationId))
                .ReturnsAsync(false);

            var command = new CreateTaskCommand(
                Title: "Task with non-member creator",
                Description: "Description",
                Status: TaskItemStatus.ToDo,
                DueDate: DateTime.UtcNow.AddDays(1),
                CreatedBy: userId,
                AssignedUserId: null,
                BoardId: boardId,
                Tags: null
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Tasks.UnauthorizedCreator);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
