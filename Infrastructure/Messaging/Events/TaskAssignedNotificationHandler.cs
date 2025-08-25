using Infrastructure.Messaging.Events;
using Microsoft.AspNetCore.SignalR;
using API.Notifications;

namespace Infrastructure.Messaging.Notifications;

public class TaskAssignedNotificationHandler
{
    private readonly IHubContext<TaskHub> _hub;

    public TaskAssignedNotificationHandler(IHubContext<TaskHub> hub)
    {
        _hub = hub;
    }

    public Task NotifyAsync(TaskAssignedEvent evt, CancellationToken ct)
    {
        // Envia para todos os clientes conectados
        return _hub.Clients.All.SendAsync("taskAssigned", evt, ct);

        // Ou, se quiser enviar apenas para o usuário específico:
        // return _hub.Clients.User(evt.AssignedUserId.ToString()).SendAsync("taskAssigned", evt, ct);
    }
}
