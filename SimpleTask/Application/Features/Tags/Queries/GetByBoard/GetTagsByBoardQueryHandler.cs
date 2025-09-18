using Application.Abstractions;
using Application.Common.Errors;
using Application.Tags.DTO;
using Domain.Modelos;
using ErrorOr;
using MediatR;

namespace Application.Tags.GetByBoard
{
    public sealed class GetTagsByBoardQueryHandler
        : IRequestHandler<GetTagsByBoardQuery, ErrorOr<List<TagDTO>>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITaskTagRepository _taskTagRepository;

        public GetTagsByBoardQueryHandler(
            ITaskRepository taskRepository,
            ITaskTagRepository taskTagRepository)
        {
            _taskRepository = taskRepository;
            _taskTagRepository = taskTagRepository;
        }

        public async Task<ErrorOr<List<TagDTO>>> Handle(GetTagsByBoardQuery query, CancellationToken cancellationToken)
        {
            // traer todas las tareas activas del board
            var tasks = await _taskRepository.GetByBoardIdAsync(query.BoardId);
            if (!tasks.Any())
            {
                return Errors.Boards.NotFound;
            }

            var tagsInUse = new HashSet<Tag>();

            foreach (var task in tasks.Where(t => t.IsActive))
            {
                var tags = await _taskTagRepository.GetTagsByTaskIdAsync(task.TaskId);
                foreach (var tag in tags)
                {
                    tagsInUse.Add(tag);
                }
            }

            var dto = tagsInUse
                .Select(t => new TagDTO(t.Name, t.Color))
                .ToList();

            return dto;
        }
    }
}
