namespace UserRequestsKafkaGenerator.Models;

public record UserRequestTask{
    public UserEvent UserEvent { get; init; } 
    public int RequestsPerMinute { get; init; }

    public UserRequestTask(int userId, string endpoint, int requestsPerMinute)
    {
        UserEvent = new UserEvent(userId, endpoint);
        RequestsPerMinute = requestsPerMinute;
    }
}