namespace Domain.Modelos;

public class Organization
{
    public Guid OrganizationId { get; set; } = Guid.NewGuid();
    public string Name { get; set; }

    public bool IsActive { get; set; } = true;

    // Relaciones
    public ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();
    public ICollection<Board> Boards { get; set; } = new List<Board>();
}
