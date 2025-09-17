using Application.Boards.DTO;
using ErrorOr;
using MediatR;

namespace Application.Boards.GetByOrganization
{
    public record GetBoardsByOrganizationQuery(Guid OrganizationId)
        : IRequest<ErrorOr<IEnumerable<BoardDTO>>>;
}
