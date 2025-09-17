using Domain.Enums;

namespace Domain.Modelos
{
    public class TaskItem
    {
        public Guid TaskId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public TaskItemStatus Status { get; set; }
        public DateTime? DueDate { get; set; }
        public Guid CreatedById { get; set; }
        public User CreatedBy { get; set; }
        public Guid? AssignedToId { get; set; }
        public User AssignedTo { get; set; }
        public Guid BoardId { get; set; }
        public Board Board { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }
}