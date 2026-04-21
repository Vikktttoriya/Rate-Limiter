using System.Text.Json;
using Confluent.Kafka;
using UserRequestsKafkaGenerator.Models;

namespace UserRequestsKafkaGenerator.Producer;

public class UserEventProducer : IUserEventProducer
{
    private readonly IProducer<Null, string> _producer;

    public UserEventProducer(string bootstrapServers)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            Acks = Acks.All
        };

        _producer = new ProducerBuilder<Null, string>(config).Build();
    }
    
    public async Task SendUserEventAsync(string topic, UserEvent userEvent, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(userEvent);

        try
        {
            await _producer.ProduceAsync(
                topic,
                new Message<Null, string> { Value = json },
                cancellationToken
            );
        }
        catch (ProduceException<Null, string> ex)
        {
            Console.WriteLine($"Error sending in '{topic}': {ex.Error.Reason}");
        }
    }

    public void Dispose()
    {
        try
        {
            _producer.Flush(TimeSpan.FromSeconds(5));
        }
        catch(ObjectDisposedException)
        {
        }

        _producer.Dispose();
        GC.SuppressFinalize(this);
    }
}