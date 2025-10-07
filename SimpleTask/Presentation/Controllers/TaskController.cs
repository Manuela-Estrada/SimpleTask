using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Tasks.CreateTask;
using Application.Tasks.UpdateTasks;
using Application.Tasks.DeleteTasks;
using Application.Tasks.GetById;
using Application.Tasks.GetFiltered;
using ErrorOr;
using Microsoft.AspNetCore.Authorization;
using Application.Tasks.UpdateTaskStatus;

namespace Presentation.Controllers
{
    [Authorize]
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

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusCommand command, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Delete(Guid id, [FromBody] DeleteTaskCommand command, CancellationToken cancellationToken)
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

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery(id), cancellationToken);

            return result.Match(
                taskDto => Ok(taskDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("filtered")]
        public async Task<IActionResult> GetFiltered([FromQuery] GetFilteredTasksQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            return result.Match(
                tasks => Ok(tasks),
                errors => Problem(errors)
            );
        }
    }
}
