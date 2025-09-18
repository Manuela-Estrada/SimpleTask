using Application.Tags.DTO;
using MediatR;
using ErrorOr;

namespace Application.Tags.GetByBoard
{
    public record GetTagsByBoardQuery(Guid BoardId) : IRequest<ErrorOr<List<TagDTO>>>;
}
