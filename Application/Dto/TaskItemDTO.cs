using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Dto
{
    public class TaskItemDTO
    {        
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public API.Domain.Enums.TaskStatus Status { get; set; } = API.Domain.Enums.TaskStatus.Pending;
        public Guid AssignedUserId { get; set; }
        public Guid CreatedByUserId { get; set; }

    }
}
