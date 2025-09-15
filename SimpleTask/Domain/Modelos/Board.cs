using System.ComponentModel.DataAnnotations;

namespace Domain.Modelos
{
    public class Board
    {
        public Guid BoardId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}