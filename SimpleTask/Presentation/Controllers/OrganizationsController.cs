using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers;
using Application.Organizations.CreatePersonalOrganization;
using Application.Organizations.CreateCollabOrganization;
using Application.Organizations.GetById;
using Application.Organizations.GetByUserId;
using Application.Organizations.AddUserToOrganization;
using ErrorOr;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class OrganizationsController : ApiController
    {
        private readonly IMediator _mediator;

        public OrganizationsController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpPost("personal")]
        public async Task<IActionResult> CreatePersonal([FromBody] CreatePersonalOrganizationCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                orgId => Ok(new { OrganizationId = orgId }),
                errors => Problem(errors)
            );
        }

        [HttpPost("collab")]
        public async Task<IActionResult> CreateCollab([FromBody] CreateCollabOrganizationCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                orgId => Ok(new { OrganizationId = orgId }),
                errors => Problem(errors)
            );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOrganizationByIdQuery(id), cancellationToken);

            return result.Match(
                orgDto => Ok(orgDto),
                errors => Problem(errors)
            );
        }

        [HttpGet("byUser")]
        public async Task<IActionResult> GetByUserId([FromQuery] Guid userId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOrganizationsByUserIdQuery(userId), cancellationToken);

            return result.Match(
                orgs => Ok(orgs),
                errors => Problem(errors)
            );
        }

        [HttpPost("{organizationId}/addUser")]
        public async Task<IActionResult> AddUserToOrganization(Guid organizationId, [FromBody] AddUserToOrganizationCommand command, CancellationToken cancellationToken)
        {
            command = command with { OrganizationId = organizationId };

            var result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                success => Ok(new { Success = success }),
                errors => Problem(errors)
            );
        }
    }
}
