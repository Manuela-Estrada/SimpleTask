using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Tags.GetByBoard;
using ErrorOr;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    public class TagsController : ApiController
    {
        private readonly IMediator _mediator;

        public TagsController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpGet("board/{boardId}/tags")]
        public async Task<IActionResult> GetTagsByBoard(Guid boardId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTagsByBoardQuery(boardId), cancellationToken);

            return result.Match(
                tags => Ok(tags),
                errors => Problem(errors)
            );
        }
    }
}
