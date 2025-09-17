using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Boards.CreateBoard;
using ErrorOr;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    public class BoardsController : ApiController
    {
        private readonly IMediator _mediator;

        public BoardsController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBoardCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                boardId => Ok(new { BoardId = boardId }),
                errors => Problem(errors)
            );
        }
    }
}
