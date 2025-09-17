using Application.Boards.DTO;
using ErrorOr;
using MediatR;
using System;

namespace Application.Boards.GetById
{
    public record GetBoardByIdQuery(Guid BoardId) : IRequest<ErrorOr<BoardDTO>>;
}
