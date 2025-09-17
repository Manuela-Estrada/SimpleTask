using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Tasks.CreateTask;
using ErrorOr;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    public class TaskController : ApiController
    {
        private readonly IMediator _mediator;

        public TaskController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                taskId => Ok(new { TaskId = taskId }),
                errors => Problem(errors)
            );
        }
    }
}
