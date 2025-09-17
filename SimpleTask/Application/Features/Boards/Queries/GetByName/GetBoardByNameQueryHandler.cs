using Application.Abstractions;
using Application.Boards.DTO;
using Application.Common.Errors;
using ErrorOr;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Boards.GetByName
{
    public sealed class GetBoardByNameQueryHandler : IRequestHandler<GetBoardByNameQuery, ErrorOr<BoardDTO>>
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardByNameQueryHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository ?? throw new ArgumentNullException(nameof(boardRepository));
        }

        public async Task<ErrorOr<BoardDTO>> Handle(GetBoardByNameQuery query, CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByNameAsync(query.OrganizationId, query.name);

            if (board is null || !board.IsActive)
            {
                return Errors.Boards.NotFound;
            }

            return new BoardDTO(
                board.BoardId,
                board.Name,
                board.IsActive
            );
        }
    }
}