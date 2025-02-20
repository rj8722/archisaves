namespace ArchiSaves.Core;

public class AsyncQueue<T>
{
    private readonly SemaphoreSlim semaphoreSlim;
    private readonly Queue<T> queue;

    public AsyncQueue()
    {
        semaphoreSlim = new SemaphoreSlim(0);
        queue = new Queue<T>();
    }

    public void Enqueue(T item)
    {
        queue.Enqueue(item);
        semaphoreSlim.Release();
    }

    public async Task<T?> DequeueAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await semaphoreSlim.WaitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return default;
        }

        return queue.Dequeue();
    }
}
