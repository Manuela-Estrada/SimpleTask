using Domain.Enums;

namespace Domain.Modelos
{
    public class Tag
    {
        public Guid TagId { get; set; }
        public string Name { get; set; }
        public TagColor Color { get; set; }

        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }
}