using Domain.Enums;

namespace Application.Users.DTO
{
    public record UserInOrganizationDTO(
        Guid UserId,
        string Username,
        string Email,
        UserRole Role
    );
}
