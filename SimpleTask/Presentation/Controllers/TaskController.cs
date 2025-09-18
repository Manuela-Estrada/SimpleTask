using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Tasks.CreateTask;
using Application.Tasks.UpdateTasks;
using Application.Tasks.DeleteTasks;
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

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskCommand command, CancellationToken cancellationToken)
        {
            if (id != command.TaskId)
            {
                return BadRequest("Task ID in route does not match Task ID in body.");
            }

            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                taskId => Ok(new { TaskId = taskId }),
                errors => Problem(errors)
            );
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteTaskCommand(id);
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                taskId => Ok(new { TaskId = taskId }),
                errors => Problem(errors)
            );
        }
    }
}
