using Application.Abstractions;
using Application.Boards.DTO;
using ErrorOr;
using MediatR;

namespace Application.Boards.GetByOrganization
{
    public class GetBoardsByOrganizationQueryHandler
        : IRequestHandler<GetBoardsByOrganizationQuery, ErrorOr<IEnumerable<BoardDTO>>>
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardsByOrganizationQueryHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<ErrorOr<IEnumerable<BoardDTO>>> Handle(GetBoardsByOrganizationQuery request, CancellationToken cancellationToken)
        {
            var boards = await _boardRepository.GetByOrganizationIdAsync(request.OrganizationId);

            var activeBoards = boards
                .Where(b => b.IsActive)
                .Select(b => new BoardDTO(b.BoardId, b.Name, b.IsActive))
                .ToList();

            return activeBoards;
        }
    }
}
