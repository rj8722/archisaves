namespace ArchiSaves.Core.Tasks;

public abstract class WorkerTask
{
    public Guid Id { get; }
    public string Type { get; }
    public string Name { get; }
    public WorkerTaskState State { get; private set; }
    public string Status { get; private set; }
    public int Progress { get; protected set; }

    public event EventHandler? OnStatusUpdated;

    protected abstract Step[] Steps { get; }

    protected WorkerTask(string type, string name)
    {
        Id = Guid.NewGuid();
        Type = type;
        Name = name;
        State = WorkerTaskState.Queued;
        Status = "Queued";
        Progress = -1;
    }

    public bool IsFinished => State switch
    {
        WorkerTaskState.Completed or WorkerTaskState.Cancelled or WorkerTaskState.Failed => true,
        _ => false
    };

    public Task RunAsync(CancellationToken token)
    {
        return Task.Run(async () =>
        {
            State = WorkerTaskState.Running;

            try
            {
                foreach (var step in Steps)
                {
                    Status = step.Name;
                    OnStatusUpdated?.Invoke(this, EventArgs.Empty);

                    await step.Action();
                }

                State = WorkerTaskState.Completed;
                Status = string.Empty;
                Progress = -1;
                OnStatusUpdated?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                State = WorkerTaskState.Failed;
                Status = $"Error: {ex.Message}";
                Progress = -1;
                OnStatusUpdated?.Invoke(this, EventArgs.Empty);
            }
        }, token); 
    }

    public void Cancel()
    {

    }

    public class Step
    {
        public required string Name { get; set; }
        public required Func<Task> Action { get; set; }
    }
}
