using Application.Users.GetByEmail;
using Application.Users.GetById;
using Application.Users.GetByOrganization;
using Application.Users.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    public class UsersController : ApiController
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                userId => Ok(new { UserId = userId }),
                errors => Problem(errors)
            );
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id));

            return result.Match(
                userDto => Ok(userDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("byEmail")]
        [Authorize]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var result = await _mediator.Send(new GetUserByEmailQuery(email));

            return result.Match(
                userDto => Ok(userDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("{organizationId}/users")]
        [Authorize]
        public async Task<IActionResult> GetUsersByOrganization(Guid organizationId, CancellationToken cancellationToken)
        {
            var query = new GetUsersByOrganizationQuery(organizationId);
            var result = await _mediator.Send(query, cancellationToken);

            return result.Match(
                users => Ok(users),
                errors => Problem(errors)
            );
        }

    }
}
