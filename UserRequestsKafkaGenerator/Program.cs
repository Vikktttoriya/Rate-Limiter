using UserRequestsKafkaGenerator.Models;
using UserRequestsKafkaGenerator.Producer;
using UserRequestsKafkaGenerator.Service;

namespace UserRequestsKafkaGenerator;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var bootstrapServers = "localhost:9092";
        if (string.IsNullOrWhiteSpace(bootstrapServers))
        {
            throw new InvalidOperationException("Empty Kafka BootstrapServers");
        }

        using var producer = new UserEventProducer(bootstrapServers);
        using var taskService = new UserRequestTaskService(producer);

        bool running = true;
        Console.WriteLine("Start service.");

        while (running)
        {
            Console.Write("> ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            var arg = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var command = arg[0].ToLower();

            try
            {
                switch (command)
                {
                    case "add":
                        if (arg.Length < 5)
                        {
                            Console.WriteLine("Need args <topic> <userId> <endpoint> <requestsPerMinute>");
                            break;
                        }

                        if (!int.TryParse(arg[2], out var userId) || !int.TryParse(arg[4], out var rpm))
                        {
                            Console.WriteLine("Invalid userId or requestsPerMinute.");
                            break;
                        }

                        var topic = arg[1];
                        var endpoint = arg[3];
                        var task = new UserRequestTask(userId, endpoint, rpm);
                        await taskService.AddOrUpdateAsync(task, topic); 
                        Console.WriteLine("done");
                        break;

                    case "delete":
                        if (arg.Length < 3)
                        {
                            Console.WriteLine("Need args <userId> <endpoint>");
                            break;
                        }

                        if (!int.TryParse(arg[1], out userId))
                        {
                            Console.WriteLine("Invalid userId.");
                            break;
                        }

                        endpoint = arg[2];
                        await taskService.DeleteAsync(userId, endpoint);
                        Console.WriteLine("done");
                        break;

                    case "exit":
                        running = false;
                        Console.WriteLine("Stopping tasks...");
                        break;

                    default:
                        Console.WriteLine("Unknown command. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        Console.WriteLine("Stop service.");
    }
}