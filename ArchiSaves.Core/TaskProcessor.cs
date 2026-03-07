using ArchiSaves.Core.Tasks;

namespace ArchiSaves.Core;

public class TaskProcessor
{
    private readonly AsyncQueue<WorkerTask> tasksQueue;

    private readonly CancellationTokenSource tokenSource;
    private readonly CancellationToken token;

    private Task? loop;

    public event EventHandler<TaskAddedEventArgs>? OnTaskAdded;

    public TaskProcessor()
    {
        tasksQueue = new AsyncQueue<WorkerTask>();

        tokenSource = new CancellationTokenSource();
        token = tokenSource.Token;
    }

    public void Start()
    {
        Task.Run(() => loop = BeginProcessing());
    }

    public void Stop()
    {
        tokenSource.Cancel();
    }

    public void Wait()
    {
        if (loop != null)
            Task.WaitAll(loop);
    }

    public void Add(WorkerTask task)
    {
        OnTaskAdded?.Invoke(this, new TaskAddedEventArgs(task));
        tasksQueue.Enqueue(task);
    }

    private async Task BeginProcessing()
    {
        while(!token.IsCancellationRequested)
        {
            var nextTask = await tasksQueue.DequeueAsync(token).ConfigureAwait(false);

            if (token.IsCancellationRequested) break;

            await nextTask!.RunAsync(token);
        }
    }

    public class TaskAddedEventArgs(WorkerTask task) : EventArgs
    {
        public WorkerTask Task => task;
    }
}
