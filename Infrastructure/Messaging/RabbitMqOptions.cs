namespace API.Messaging
{
    public class RabbitMqOptions
    {
        public string HostName { get; set; } = "rabbitmq";
        public string Queue { get; set; } = "task-events";
        public string Exchange { get; set; } = "task-events";   
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
    }
}
