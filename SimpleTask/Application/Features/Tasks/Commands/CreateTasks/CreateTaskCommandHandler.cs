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
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTaskCommandHandler(
            ITaskRepository taskRepository,
            ITagRepository tagRepository,
            ITaskTagRepository taskTagRepository,
            IUserRepository userRepository,
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _taskRepository = taskRepository;
            _tagRepository = tagRepository;
            _taskTagRepository = taskTagRepository;
            _userRepository = userRepository;
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(CreateTaskCommand command, CancellationToken cancellationToken)
        {
            var createdBy = await _userRepository.GetByIdAsync(command.CreatedBy);
            var assignedTo = await _userRepository.GetByIdAsync(command.AssignedUserId);
            var board = await _boardRepository.GetByIdAsync(command.BoardId);

            if (createdBy == null || !createdBy.IsActive)
            {
                return Errors.Users.UserNotFound;
            } else if (assignedTo == null || !assignedTo.IsActive)
            {
                return Errors.Users.UserNotFound;
            } else if (board == null || !board.IsActive)
            {
                return Errors.Boards.NotFound;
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

            // Procesar Tags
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

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.TaskId;
        }
    }
}
