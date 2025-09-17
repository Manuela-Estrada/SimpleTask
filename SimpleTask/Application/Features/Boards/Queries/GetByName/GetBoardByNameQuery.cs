using Application.Boards.DTO;
using ErrorOr;
using MediatR;
using System;

namespace Application.Boards.GetByName
{
    public record GetBoardByNameQuery(Guid OrganizationId, string name) : IRequest<ErrorOr<BoardDTO>>;
}
