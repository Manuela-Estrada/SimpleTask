using Application.Abstractions;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Tasks.CreateTask
{
    public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, ErrorOr<Guid>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITagRepository _tagRepository;
        private readonly ITaskTagRepository _taskTagRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTaskCommandHandler(
            ITaskRepository taskRepository,
            ITagRepository tagRepository,
            ITaskTagRepository taskTagRepository,
            IUserRepository userRepository,
            IUserOrganizationRepository userOrganizationRepository,
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _tagRepository = tagRepository;
            _taskTagRepository = taskTagRepository;
            _userRepository = userRepository;
            _userOrganizationRepository = userOrganizationRepository;
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(CreateTaskCommand command, CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(command.BoardId);

            if (board == null || !board.IsActive)
            {
                return Errors.Boards.NotFound;
            }

            if (command.CreatedBy != null)
            {
                var createdBy = await _userRepository.GetByIdAsync(command.CreatedBy);

                if (createdBy == null || !createdBy.IsActive)
                    return Errors.Users.UserNotFound;

                var isMember = await _userOrganizationRepository
                    .IsUserInOrganizationAsync(command.CreatedBy, board.OrganizationId);

                if (!isMember)
                    return Errors.Tasks.UnauthorizedCreator;
            }

            if (command.AssignedUserId != null)
            {
                var assignedTo = await _userRepository.GetByIdAsync(command.AssignedUserId.Value);

                if (assignedTo == null || !assignedTo.IsActive)
                    return Errors.Users.UserNotFound;

                var isMember = await _userOrganizationRepository
                    .IsUserInOrganizationAsync(command.AssignedUserId.Value, board.OrganizationId);

                if (!isMember)
                    return Errors.Tasks.UserIsNotMember;
            }

            var task = new TaskItem
            {
                TaskId = Guid.NewGuid(),
                Title = command.Title,
                Description = command.Description,
                Status = command.Status,
                DueDate = command.DueDate,
                CreatedById = command.CreatedBy,
                AssignedToId = command.AssignedUserId,
                BoardId = command.BoardId,
                IsActive = true
            };

            await _taskRepository.AddAsync(task);

            // Procesar Tags solo si hay tags
            if (command.Tags != null && command.Tags.Count > 0)
            {
                foreach (var tagDto in command.Tags)
                {
                    var tag = await _tagRepository.GetByNameAsync(tagDto.Name);
                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            TagId = Guid.NewGuid(),
                            Name = tagDto.Name,
                            Color = tagDto.Color
                        };
                        await _tagRepository.AddAsync(tag);
                    }

                    await _taskTagRepository.AddAsync(task.TaskId, tag.TagId);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.TaskId;
        }
    }
}
