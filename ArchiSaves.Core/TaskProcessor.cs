using ArchiSaves.Core.Tasks;

namespace ArchiSaves.Core;

public class TaskProcessor
{
    private readonly AsyncQueue<IWorkerTask> tasksQueue;

    private readonly CancellationTokenSource tokenSource;
    private readonly CancellationToken token;

    private Task? loop;

    public TaskProcessor()
    {
        tasksQueue = new AsyncQueue<IWorkerTask>();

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

    public void Add(IWorkerTask task)
    {
        tasksQueue.Enqueue(task);
    }

    private async Task BeginProcessing()
    {
        while(!token.IsCancellationRequested)
        {
            var nextTask = await tasksQueue.DequeueAsync(token).ConfigureAwait(false);

            if (token.IsCancellationRequested) break;

            await nextTask.RunAsync(token);
        }
    }
}
