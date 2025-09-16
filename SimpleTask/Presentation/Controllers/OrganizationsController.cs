using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers;
using Application.Organizations.CreatePersonalOrganization;
using Application.Organizations.CreateCollabOrganization;
using ErrorOr;

namespace Presentation.Controllers
{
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
    }
}
