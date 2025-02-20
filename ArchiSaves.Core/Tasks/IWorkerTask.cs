namespace ArchiSaves.Core.Tasks;

public interface IWorkerTask
{
    Guid Id { get; }
    string Type { get; }
    string Name { get; }
    WorkerTaskState State { get; }
    string Status { get; }
    int Progress { get; }

    Task RunAsync(CancellationToken token);
}
