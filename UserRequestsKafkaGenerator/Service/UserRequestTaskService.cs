using System.Collections.Concurrent;
using UserRequestsKafkaGenerator.Models;
using UserRequestsKafkaGenerator.Producer;

namespace UserRequestsKafkaGenerator.Service;

public class UserRequestTaskService : IDisposable
{
    private readonly IUserEventProducer _producer;
    private readonly ConcurrentDictionary<UserEvent, (UserRequestTask Task, CancellationTokenSource Cts, Task RunningTask)> _tasks = new();

    public UserRequestTaskService(IUserEventProducer producer)
    {
        _producer = producer;
    }
    
    public async Task AddOrUpdateAsync(UserRequestTask task, string topic)
    {
        if (_tasks.TryGetValue(task.UserEvent, out var existing))
        {
            existing.Cts.Cancel();
            await existing.RunningTask;
        }

        var cts = new CancellationTokenSource();
        var runningTask = RunTaskAsync(task, topic, cts.Token);
        
        _tasks[task.UserEvent] = (task, cts, runningTask);

        Console.WriteLine("start new task");
    }

    public async Task DeleteAsync(int userId, string endpoint)
    {
        var key = new UserEvent(userId, endpoint);

        if (_tasks.TryRemove(key, out var taskInfo))
        {
            taskInfo.Cts.Cancel();
            await taskInfo.RunningTask;
        }
    }
    
    private async Task RunTaskAsync(UserRequestTask task, string topic, CancellationToken token)
    {
        var interval = task.RequestsPerMinute > 0 
            ? TimeSpan.FromMinutes(1.0 / task.RequestsPerMinute)
            : TimeSpan.FromMinutes(1);

        try
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await _producer.SendUserEventAsync(topic, task.UserEvent, token);
                    await Task.Delay(interval, token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"error in running task: {ex.Message}");
                }
            }
        }
        finally
        {
            _tasks.TryRemove(task.UserEvent, out _);
            Console.WriteLine("task stopped.");
        }
    }


    private async Task StopAllAsync()
    {
        if (_tasks.IsEmpty)
            return;
        
        foreach (var task in _tasks)
        {
            task.Value.Cts.Cancel();
        }

        try
        {
            await Task.WhenAll(_tasks.Select(t => t.Value.RunningTask));
        }
        catch (Exception e)
        {
            Console.WriteLine($"error while stopping task: {e.Message}");
        }
        
        Console.WriteLine("tasks stopped.");
    }

    public void Dispose()
    {
        StopAllAsync().ConfigureAwait(false).GetAwaiter().GetResult(); 
        _producer.Dispose();
        GC.SuppressFinalize(this);
    }
}