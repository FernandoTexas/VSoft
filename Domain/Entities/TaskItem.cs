using API.Domain.Enums;
namespace API.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;
        public Guid AssignedUserId { get; set; }        
        public Guid CreatedByUserId { get; set; }
    }
}
