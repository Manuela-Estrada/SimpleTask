using System.ComponentModel.DataAnnotations;

namespace Domain.Modelos
{
    public class Board
    {
        public int BoardId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}