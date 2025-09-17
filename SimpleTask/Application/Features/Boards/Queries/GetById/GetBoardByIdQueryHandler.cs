using Application.Abstractions;
using Application.Boards.DTO;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Boards.GetById
{
    public sealed class GetBoardByIdQueryHandler : IRequestHandler<GetBoardByIdQuery, ErrorOr<BoardDTO>>
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardByIdQueryHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository ?? throw new ArgumentNullException(nameof(boardRepository));
        }

        public async Task<ErrorOr<BoardDTO>> Handle(GetBoardByIdQuery query, CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(query.BoardId);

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
