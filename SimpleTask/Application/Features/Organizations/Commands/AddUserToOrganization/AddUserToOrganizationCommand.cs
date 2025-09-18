using Domain.Enums;
using ErrorOr;
using MediatR;

namespace Application.Organizations.AddUserToOrganization
{
    public record AddUserToOrganizationCommand(
        Guid OrganizationId,
        string Email,
        UserRole Role
    ) : IRequest<ErrorOr<bool>>;
}
