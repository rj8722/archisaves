using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;

namespace ArchiSaves.Core.Tasks;

public class RestoreTask : IWorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly IArchive archive;

    private readonly Action<IWorkerTask> onStatusUpdate;

    public Guid Id { get; }
    public string Name { get; }
    public WorkerTaskState State { get; private set; }
    public string Status { get; private set; }
    public int Progress { get; private set; }
    public string Type => "Restore";

    public RestoreTask(BaseSaveHandler saveHandler, IArchive archive, Action<IWorkerTask> onStatusUpdate)
    {
        this.saveHandler = saveHandler;
        this.archive = archive;

        this.onStatusUpdate = onStatusUpdate;

        Id = Guid.NewGuid();
        Name = this.saveHandler.GameName;
        State = WorkerTaskState.Queued;
        Status = "Queued";
        Progress = -1;
    }

    public Task RunAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            try
            {
                State = WorkerTaskState.Running;
                Status = "Restoring Backup";
                onStatusUpdate(this);

                archive.WithArchiveReader(saveHandler.Restore);

                State = WorkerTaskState.Completed;
                Status = string.Empty;
                Progress = -1;
                onStatusUpdate(this);
            }
            catch (Exception ex)
            {
                State = WorkerTaskState.Failed;
                Status = $"Error: {ex.Message}";
                Progress = -1;
                onStatusUpdate(this);
            }
        }, token);
    }
}
