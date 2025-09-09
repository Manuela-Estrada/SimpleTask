using Domain.Enums;

namespace Domain.Modelos
{
    public class UserOrganization
    {
        public Guid UserId { get; set; }
        public User User { get; set; }
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }

        public UserRole Role { get; set; }
    }
}