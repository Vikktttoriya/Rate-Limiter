using UserRequestsKafkaGenerator.Models;

namespace UserRequestsKafkaGenerator.Producer;

public interface IUserEventProducer : IDisposable
{
    Task SendUserEventAsync(string topic, UserEvent userEvent, CancellationToken cancellationToken);
}