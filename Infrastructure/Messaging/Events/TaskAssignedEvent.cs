using System.Text.Json.Serialization;

namespace Infrastructure.Messaging.Events
{
    public record TaskAssignedEvent(
        [property: JsonPropertyName("taskId")] Guid TaskId,
        [property: JsonPropertyName("assignedUserId")] Guid AssignedUserId,
        [property: JsonPropertyName("title")] string Title
    );
}
