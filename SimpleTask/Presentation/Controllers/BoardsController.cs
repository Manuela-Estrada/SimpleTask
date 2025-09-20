using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Boards.CreateBoard;
using Application.Boards.GetById;
using Application.Boards.GetByName;
using Application.Boards.GetByOrganization;
using ErrorOr;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{
    [Authorize]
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBoardByIdQuery(id), cancellationToken);

            return result.Match(
                boardDto => Ok(boardDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("byName")]
        public async Task<IActionResult> GetByName([FromQuery] Guid organizationId, [FromQuery] string name, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBoardByNameQuery(organizationId, name), cancellationToken);

            return result.Match(
                boardDto => Ok(boardDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("byOrganization")]
        public async Task<IActionResult> GetByOrganization([FromQuery] Guid organizationId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBoardsByOrganizationQuery(organizationId), cancellationToken);

            return result.Match(
                boards => Ok(boards),
                errors => Problem(errors)
            );
        }
    }
}
