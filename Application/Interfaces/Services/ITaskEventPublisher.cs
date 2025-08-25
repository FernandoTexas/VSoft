using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface ITaskEventPublisher
    {
        Task PublishAssignedAsync(Guid taskId, Guid assignedUserId, string title, CancellationToken ct = default);
    }
}
