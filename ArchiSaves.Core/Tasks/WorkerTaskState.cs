namespace ArchiSaves.Core.Tasks;

public enum WorkerTaskState
{
    Queued,
    Running,
    Completed,
    Cancelled,
    Failed
}
